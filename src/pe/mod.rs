/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   mod.rs                                             :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/04 13:49:35 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 16:09:52 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use crate::pe::layouts::{
        DIRECTORY_NAMES,
        dos_header,
        pe_signature,
        file_header,
        is_32_or_64,
        optional_header_32,
        optional_header_64,
        data_directory,
        section_header,
        cli_header,
};

use crate::core::{
    display::{
        display_dos,
        display_sections,
        display_data_dirs,
        display_opt_header,
        display_file_header,
    },
    part::{
        parse_part,
        Part,
    }
};

pub mod layouts;

pub struct PeFile {
    pub data: Vec<u8>,
    pub dos_header: Part,
    pub file_header: Part,
    pub optional_header: Part,
    pub data_directories: Vec<Part>,
    pub sections: Vec<Part>,
}

impl PeFile {
    pub fn parse(data: Vec<u8>) -> Option<PeFile> {

        let dos_header = parse_part(&data, 0, "DOS Header", dos_header::LAYOUT).expect("DOS Header illisible");
        let e_lfanew = dos_header.get_usize(dos_header::E_LFANEW).expect("e_lfanew is missing");

        let pe_sig: Part = parse_part(&data, e_lfanew, "PE Signature", pe_signature::LAYOUT).expect("PE Sig doesn't exist");

        let file_header = parse_part(&data, e_lfanew + 0x04, "File Header", file_header::LAYOUT).expect("File Header is missing");

        let (opt_header, opt_size, rva_count_fields) = parse_opt_header(&data, e_lfanew + 0x18).expect("Optional Header is missing");
        let optional_header: Part = opt_header;

        let data_directories: Vec<Part> = parse_data_directories(&data, e_lfanew + 0x18 + opt_size, rva_count_fields).expect("Data Directories not founds");

        let sections_offset = e_lfanew + 0x18 + file_header.get_usize(file_header::OPT_HEADER_SIZE).expect("...");
        let sections_count = file_header.get_usize(file_header::NUMBER_OF_SECTIONS).expect("Field not found");
        let sections: Vec<Part> = parse_sections(&data, sections_offset, sections_count).expect("Sections are missing");

        Some(PeFile {
            data,
            dos_header,
            file_header,
            optional_header,
            data_directories,
            sections,
        })
    }

    pub fn rva_to_offset(&self, rva: usize) -> Option<usize> {
        for section in &self.sections {
            let va = section.get_usize(section_header::VIRTUAL_ADDRESS)?;
            let vsize = section.get_usize(section_header::VIRTUAL_SIZE)?;
            let raw_ptr = section.get_usize(section_header::PTR_TO_RAW_DATA)?;
            let raw_size = section.get_usize(section_header::SIZEOF_RAW_DATA)?;

            if rva >= va && rva < va + vsize.max(raw_size) {
                let delta = rva - va;
                if delta >= raw_size {
                    return None;
                }
                return Some(raw_ptr + delta);
            }
        }
        None
    }

    pub fn display(&self) {
        display_dos(&self.dos_header);
        display_file_header(&self.file_header);
        display_opt_header(&self.optional_header);
        display_data_dirs(&self.data_directories);
        display_sections(&self.sections, &self.data);
    }
}

fn parse_opt_header(bytes: &[u8], offset: usize) -> Option<(Part, usize, usize)> {
    let is_32_or_64 = parse_part(&bytes, offset, "PE 32/32+", is_32_or_64::LAYOUT).expect("No Magic Found");
    let magic32_64 = is_32_or_64.get_usize(is_32_or_64::MAGIC).expect("Magic is missing");

    let (opt_layout, opt_size, rva_count_field) = match magic32_64 {
        0x10B => (optional_header_32::LAYOUT, optional_header_32::SIZE, optional_header_32::RVA_NUM_AND_SIZES),
        0x20B => (optional_header_64::LAYOUT, optional_header_64::SIZE, optional_header_64::RVA_NUM_AND_SIZES),
        _ => {
            eprintln!("Unknown Magic: {:#X}", magic32_64);
            std::process::exit(1);
        }
    };
    let opt_header = parse_part(&bytes, offset, "Optional Header", opt_layout).expect("Optional Header is missung");
    let count = opt_header.get_usize(rva_count_field)?;
    Some((opt_header, opt_size, count))
}

fn parse_data_directories(bytes: &[u8], offset: usize, count: usize) -> Option<Vec<Part>> {
    Some((0..count.min(16))
        .map(|i| parse_part(&bytes, offset + i * data_directory::SIZE, "Data Directory", data_directory::LAYOUT))
        .collect::<Option<Vec<_>>>()
        .expect("Data Directories are missing"))
}

fn parse_sections(bytes: &[u8], offset: usize, count: usize) -> Option<Vec<Part>> {
    Some((0..count)
        .map(|i| parse_part(&bytes, offset + i * section_header::SIZE, "Section Header", section_header::LAYOUT))
        .collect::<Option<Vec<_>>>()
        .expect("Section Header is missing"))
}
