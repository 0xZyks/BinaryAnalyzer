/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   main.rs                                            :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/01 21:43:42 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/01 21:55:46 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use std::{fs};

fn main() {
    let path = "/home/zyks/Documents/Lab/BinaryAnalyzer/tests/fixtures/bin/Kitchensink.release.dll";
    let bytes = fs::read(path).unwrap();

    let mut content = String::from("");
    for binary_pair in bytes.chunks_exact(2) {
        let short = u16::from_le_bytes([binary_pair[0], binary_pair[1]]);
        content.push_str(&format!("{:x}", short));
    }

    let _ = fs::write("/home/zyks/Documents/Lab/BinaryAnalyzer/bin_output.txt", content);
}

struct Section {
    name: [u8; 8],
    virtual_size: u32,
    virtual_address: u32,
    size_of_raw_data: u32,
    pointer_to_raw_data: u32,
    characteristics: u32,
}

impl Section {
    fn contain_rva(&self, rva: u32) -> bool {
        rva >= self.virtual_address
            && rva < self.virtual_size + self.virtual_size.max(self.size_of_raw_data)
    }

    fn rva_to_offset(&self, rva: u32) -> u32 {
        rva - self.virtual_address + self.pointer_to_raw_data
    }

    fn data<'a>(&self, file: &'a [u8]) -> Option<&'a [u8]> {
        let start = self.pointer_to_raw_data as usize;
        let end = start + self.size_of_raw_data as usize;
        file.get(start..end)
    }
}
