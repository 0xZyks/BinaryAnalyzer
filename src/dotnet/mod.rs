/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   mod.rs                                             :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/04 21:11:57 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 22:04:41 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

pub mod metadata;

use crate::core::{
    part::{
        Part,
        parse_part,
    },
    display::{
        display_parts,
        display_part,
    }
};

use crate::pe::{
    PeFile,
    layouts::{
        cli_header,
        data_directory,
    },
};

pub struct DotNetFile {
    pub data: Vec<u8>,
    pub cli_header: Part,
}

impl DotNetFile {
    pub fn from_pe(pe: &PeFile) -> Option<DotNetFile> {
       let clr_dir = pe.data_directories.get(14)?;
       let rva = clr_dir.get_usize(data_directory::VIRTUAL_ADDRESS)?;

       if rva == 0 {
           return None;
       }

       let offset = pe.rva_to_offset(rva)?;
       let cli_header = parse_part(&pe.data, offset, "CLI Header", cli_header::LAYOUT)?;

       if cli_header.get_usize(cli_header::CB)? != 0x48 {
           return None;
       }

       Some(DotNetFile {
           data: pe.data.clone(),
           cli_header,
       })
    }

    pub fn display(&self) {
        display_part(&self.cli_header, &self.data, None, &[]);
    }
}
