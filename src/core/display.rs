/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   display.rs                                         :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/04 15:52:21 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 16:10:07 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use crate::{core::part::Part};
use crate::pe::layouts::{
    DIRECTORY_NAMES,
};

pub fn display_dos(dos_header: &Part) {
    println!("------------");
    for (name, value) in &dos_header.fields {
        println!("{:<32} {:?}", name, value);
    }
}

pub fn display_file_header(file_header: &Part) {
    println!("------------");
    for (name, value) in &file_header.fields {
        println!("{:<32} {:?}", name, value);
    }
}

pub fn display_opt_header(optional_header: &Part) {
    println!("-------------------");
    for (name, value) in &optional_header.fields {
        println!("{:<32}: {:?}", name, value);
    }
}

pub fn display_data_dirs(data_directories: &[Part]) {
    println!("-------------------");
    for (i, dir) in data_directories.iter().enumerate() {
        println!("\t--- [{}] - {}", i + 1, DIRECTORY_NAMES[i]);
        for (name, value) in &dir.fields {
            println!("{:<32}: {:?}", name, value);
        }
    }
}

pub fn display_sections(sections: &[Part], bytes: &[u8]) {
    println!("-------------------");
    for section in sections {
        for (name, value) in &section.fields {
            if name == &"Name" {
                if let Some(bytes) = value.as_bytes(&bytes) {
                    let u8_name = String::from_utf8_lossy(bytes);
                    println!("\t--- Section {}", u8_name.trim_end_matches('\0'));
                }
            }
            else  {
                println!("{:<32}: {:?}", name, value);
            }
        }
    }
}
