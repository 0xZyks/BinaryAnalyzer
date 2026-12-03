/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   main.rs                                            :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/01 21:43:42 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/03 21:23:31 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

mod core;

use core::{
    reader,
    part
};
use std::{
    fs,
    env::args,
    path::Path,
    process::{
        exit,
    },
};

fn main() {
    let args: Vec<String> = args().collect();

    if args.len() <= 1 {
        eprintln!("Missing binary, try with putting file path <cargo run -- file_path>");
        exit(1);
    }
    let b_path = Path::new(&args[1]);
    let f_name = b_path.file_name().and_then(|n| n.to_str()).unwrap_or("unknown");

    let bytes = fs::read(b_path).expect("Can't read provided file");

    println!("-------------------");
    println!("File name: {} - Len: {}", f_name, bytes.len());
    let pe = PeFile::parse(&bytes).expect("Not a PE File");
    pe.display();
    println!("-------------------");
}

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
