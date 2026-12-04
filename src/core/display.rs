/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   display.rs                                         :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/04 15:52:21 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 20:56:51 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use crate::core::part::{
    Part,
};

pub fn display_fields(part: &Part, data: &[u8], skip: &[&str]) {
    for (name, value) in &part.fields {
        if skip.contains(name) {
            continue;
        }
        match value.as_bytes(data) {
            Some(raw) => println!("{:<32}: {}", name, format_bytes(raw)),
            None => println!("{:<32}: {}", name, value),   // utilise ton impl Display
        }
    }
}

pub fn display_part(part: &Part, data: &[u8], title: Option<&str>, skip: &[&str]) {
    println!("------------------------");
    println!("------------ {} (@ {:#X})", title.unwrap_or(part.name), part.offset);
    println!("------------------------");
    display_fields(part, data, skip);
}

pub fn display_parts<F>(parts: &[Part], data: &[u8], skip: &[&str], title_of: F)
where
    F: Fn(usize, &Part) -> String,
{
    for (i, part) in parts.iter().enumerate() {
        let title = title_of(i, part);
        display_part(part, data, Some(&title), skip);
    }
}

fn format_bytes(raw: &[u8]) -> String {
    let trimmed: &[u8] = match raw.iter().rposition(|&b| b != 0) {
        Some(last) => &raw[..=last],
        None => &[],                       // que des zéros
    };

    let is_text = !trimmed.is_empty() && trimmed.iter().all(|b| b.is_ascii_graphic());

    if is_text {
        String::from_utf8_lossy(trimmed).to_string()
    } else {
        raw.iter().map(|b| format!("{:02X}", b)).collect::<Vec<_>>().join(" ")
    }
}
