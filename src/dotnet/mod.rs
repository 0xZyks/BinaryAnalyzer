/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   mod.rs                                             :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/04 21:11:57 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/05 02:33:54 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

pub mod metadata;

use crate::{
    core::{
        part::{
            Part,
            parse_part,
        },
        display::{
            display_part,
            display_parts,
        }
    },
    pe::{
        PeFile,
        layouts::{
            cli_header,
            data_directory,
        }
    },
    dotnet::{
        metadata::{
            Metadata,
            Stream,
        }
    }
};

pub struct DotNetFile {
    pub data: Vec<u8>,
    pub cli_header: Part,
    pub metadata: Metadata,
}

impl DotNetFile {
    pub fn from_pe(pe: &PeFile) -> Option<DotNetFile> {
        let data = pe.data.clone();
        let clr_dir = pe.data_directories.get(14)?;
        let rva = clr_dir.get_usize(data_directory::VIRTUAL_ADDRESS)?;

        if rva == 0 {
            return None;
        }

        let offset = pe.rva_to_offset(rva)?;
        let cli_header = parse_part(&data, offset, "CLI Header", cli_header::LAYOUT)?;

        if cli_header.get_usize(cli_header::CB)? != 0x48 {
            return None;
        }

        let root_rva = cli_header.get_usize(cli_header::MD_RVA)?;
        let root_offset = pe.rva_to_offset(root_rva)?;

        let metadata = Metadata::parse_md(&data, root_offset)?;

        Some(DotNetFile {
            data,
            cli_header,
            metadata
        })
    }

    pub fn display(&self) {
        display_part(&self.cli_header, &self.data, None, &[]);
        display_part(&self.metadata.root, &self.data, None, &[]);
        println!("Version: {}", self.metadata.version);
        display_part(&self.metadata.root_tail, &self.data, None, &[]);
        Self::display_streams(&self.metadata.streams, &self.data);
    }

    pub fn display_streams(streams: &[Stream], data: &[u8]) {
        for stream in streams {
            let title = format!("Stream {} (données @ {:#X}, {} octets)", stream.name, stream.offset, stream.size);
            display_part(&stream.header, data, Some(&title), &[]);
        }
    }
}
