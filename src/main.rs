/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   main.rs                                            :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/01 21:43:42 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 21:47:16 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

mod core;
mod pe;
mod dotnet;

use std::{
    fs,
    env::args,
    path::Path,
    process::{
        exit,
    },
};

use crate::{dotnet::DotNetFile, pe::PeFile};

fn main() {
    let args: Vec<String> = args().collect();

    if args.len() <= 1 {
        eprintln!("Missing binary, try with putting file path <cargo run -- file_path>");
        exit(1);
    }

    let b_path = Path::new(&args[1]);
    let bytes = fs::read(b_path).expect("Can't read provided file");

    let pe = PeFile::parse(bytes).unwrap_or_else(|| {
        eprintln!("Invalid or truncated PE File");
        exit(1);
    });

    pe.display();

    let dotnet = DotNetFile::from_pe(&pe).expect("No CLI Header Found");
    dotnet.display();
}
