/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   metadata.rs                                        :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/04 22:05:41 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/05 02:24:22 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use crate::{
    core::{
        display::display_part, part::{
            Part,
            parse_part,
        }
    }, pe::layouts::{
            metadata_root,
            metadata_root_tail,
            stream_header,
        }
};

pub struct Stream {
    pub name: String,
    pub header: Part,
    pub offset: usize,
    pub size: usize,
}

pub struct Metadata {
    pub root: Part,
    pub version: String,
    pub root_tail: Part,
    pub streams: Vec<Stream>,
}

impl Metadata {
    pub fn parse_md(data: &[u8], root: usize) -> Option<Metadata> {
        let root_part = parse_part(data, root, "Metadata Root", metadata_root::LAYOUT)?;
        let len = root_part.get_usize(metadata_root::LENGTH)?;
        let version = read_version(data, root, len)?.to_string();

        let root_tail = parse_part(data, root + 0x10 + len, "Metadata Root Tail", metadata_root_tail::LAYOUT)?;
        let count = root_tail.get_usize(metadata_root_tail::STREAMS)?;

        let mut streams = Vec::with_capacity(count);
        let mut cursor = root + 0x14 + len;
        for _ in 0..count {
            let header = parse_part(data, cursor, "Stream Header", stream_header::LAYOUT)?;
            let (name, padded) = read_stream_name(data, cursor + 8)?;

            streams.push(Stream {
                name: name.to_string(),
                offset: root + header.get_usize(stream_header::OFFSET)?,
                size: header.get_usize(stream_header::STREAM_SIZE)?,
                header,
            });

            cursor += 8 + padded;
        }

        Some(Metadata {
            root: root_part,
            version,
            root_tail,
            streams
        })
    }
}

fn read_version(data: &[u8], root: usize, length: usize) -> Option<&str> {
    let raw = data.get(root + 0x10..root + 0x10 + length)?;
    let end = raw.iter().position(|&b| b == 0).unwrap_or(raw.len());
    str::from_utf8(&raw[..end]).ok()
}

fn read_stream_name(data: &[u8], offset: usize) -> Option<(&str, usize)> {
    let raw = data.get(offset..)?;
    let len = raw.iter().position(|&b| b == 0)?;
    let name = str::from_utf8(&raw[..len]).ok()?;
    let padded = (len + 1 + 3) & !3;
    Some((name, padded))
}
