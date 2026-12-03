/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   main.rs                                            :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/01 21:43:42 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 00:36:22 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

mod core;
mod pe;

use core::{
    reader,
    part::{
        parse_part,
    }
};

use std::{
    fs,
    env::args,
    path::Path,
    process::{
        exit,
    },
};

use pe::{
    layouts::{
        dos_header,
        pe_signature,
        file_header,
        is_32_or_64,
        optional_header_32,
        optional_header_64,
    },
};

fn main() {
    let args: Vec<String> = args().collect();

    if args.len() <= 1 {
        eprintln!("Missing binary, try with putting file path <cargo run -- file_path>");
        exit(1);
    }

    let b_path = Path::new(&args[1]);
    let bytes = fs::read(b_path).expect("Can't read provided file");

    let dos = parse_part(&bytes, 0, "DOS Header", dos_header::LAYOUT).expect("DOS Header illisible");

    let e_lfanew = dos.get_usize(dos_header::E_LFANEW).expect("e_lfanew is missing");

    println!("-------------------");
    for (name, value) in &dos.fields {
        println!("{:<12}: {:?}", name, value);
    }

    let sig = parse_part(&bytes, e_lfanew, "PE Signature", pe_signature::LAYOUT).expect("PE Sig doesn't exist");
    println!("-------------------");
    for (name, value) in &sig.fields {
        println!("{:<12}: {:?}", name, value);
    }

    let file_header = parse_part(&bytes, e_lfanew + 0x04, "File Header", file_header::LAYOUT).expect("File Header is missing");
    println!("-------------------");
    for (name, value) in &file_header.fields {
        println!("{:<24}: {:?}", name, value);
    }

    let is_32_or_64 = parse_part(&bytes, e_lfanew + 0x18, "PE 32/32+", is_32_or_64::LAYOUT).expect("No Magic Found");
    let magic32_64 = is_32_or_64.get_usize(is_32_or_64::MAGIC).expect("Magic is missing");
    let opt_header = if magic32_64 == 0x10B {
        parse_part(&bytes, e_lfanew + 0x18,  "Optional Header", optional_header_32::LAYOUT).expect("Optional Header is missing")
    } else {
        parse_part(&bytes, e_lfanew + 0x18,  "Optional Header", optional_header_64::LAYOUT).expect("Optional Header is missing")
    };
    println!("-------------------");
    for (name, value) in &opt_header.fields {
        println!("{:<32}: {:?}", name, value);
    }
}

/*
#[warn(dead_code)]
struct PeFile {
    e_lfanew: usize,
    file_header: usize,
    machine: u16,
    num_sec: u16,
    t_datastamp: u32,
    ptr_to_sym: u32,
    num_syms: u32,
    optheader_size: u16,
    characteristics: u16,
}

#[warn(dead_code)]
impl PeFile {
    fn  parse(bytes: &[u8]) -> Option<PeFile> {
        let e_lfanew = reader::read_u32(bytes, 0x3C)?  as usize;
        if !PeFile::is_valid_format(e_lfanew, bytes) {
            return None;
        }
        let file_header = e_lfanew + 4;
        Some(PeFile {
            e_lfanew,
            file_header,
            machine: reader::read_u16(bytes, file_header)?,
            num_sec: reader::read_u16(bytes,  file_header + 2)?,
            t_datastamp: reader::read_u32(bytes, file_header + 4)?,
            ptr_to_sym: reader::read_u32(bytes, file_header + 8)?,
            num_syms: reader::read_u32(bytes, file_header + 12)?,
            optheader_size: reader::read_u16(bytes, file_header + 16)?,
            characteristics: reader::read_u16(bytes, file_header + 18)?,
        })
    }

    fn display(&self) {
        println!("-------------------");

        println!("e_lfanew: {:#x}", self.e_lfanew);
        println!("COFF Header offset: {:#x}", self.file_header);
        println!("Machine: {:#x}", self.machine);
        println!("Number of Sections: {:#x}", self.num_sec);
        println!("TimeDataStamp: {:#x}", self.t_datastamp);
        println!("Pointer To Symnol: {:#x}", self.ptr_to_sym);
        println!("Number of Symbols: {:#x}", self.num_syms);
        println!("Optional Header Size: {:#x}", self.optheader_size);
        println!("Characteristics: {:#x}", self.characteristics);
    }

    fn is_valid_format(e_lfanew: usize, bytes: &[u8]) -> bool {
        let Some(end) = e_lfanew.checked_add(4) else {
            return false;
        };

        bytes.starts_with(b"MZ")
            && bytes.get(e_lfanew..end).is_some_and(|sig| sig == b"PE\0\0")
    }
}
*/
