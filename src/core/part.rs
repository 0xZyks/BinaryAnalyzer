/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   part.rs                                            :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/03 21:17:22 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 20:47:14 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use core::fmt;
use std::{
    fmt::{
        Display,
    }
};

use crate::core::reader::{
    read_u8,
    read_u16,
    read_u32,
    read_u64,
};

// #############################################################################
// ###############################################################
// ###################### STRUCTS

#[derive(Debug, Clone, Copy)]
pub enum Kind {
    Byte,
    Word,
    Dword,
    Qword,
    Bytes(usize),
}

#[derive(Debug, Clone, Copy)]
pub struct FieldDef {
    pub name: &'static str,
    pub offset: usize,
    pub kind: Kind,
}

#[derive(Debug, Clone, Copy)]
pub enum Value {
    Byte(u8),
    Word(u16),
    Dword(u32),
    Qword(u64),
    Bytes { offset: usize, len: usize },
}

#[derive(Debug)]
pub struct Part {
    pub name: &'static str,
    pub offset: usize,
    pub fields: Vec<(&'static str, Value)>
}

// #############################################################################
// ###############################################################
// ###################### IMPLS

impl Part {
    pub fn get(&self, def: FieldDef) -> Option<Value> {
        self.fields.iter().find(|(n, _)| *n == def.name).map(|(_, v)| *v)
    }

    pub fn get_usize(&self, def: FieldDef) -> Option<usize> {
        self.get(def)?.as_usize()
    }
}

impl Value {
    pub fn as_usize(self) -> Option<usize> {
        match self {
            Value::Byte(v) => Some(v as usize),
            Value::Word(v) => Some(v as usize),
            Value::Dword(v) => Some(v as usize),
            Value::Qword(v) => usize::try_from(v).ok(),
            Value::Bytes { .. } => None,
        }
    }

    pub fn as_bytes<'a>(self, data: &'a [u8]) -> Option<&'a [u8]> {
        match self {
            Value::Bytes { offset, len } => data.get(offset..offset + len),
            _ => None
        }
    }
}

impl Display for Value {
    fn fmt(&self, f: &mut fmt::Formatter) -> fmt::Result {
        match self {
            Value::Byte(v)  => write!(f, "{:#04X}", v),    // 0x30
            Value::Word(v)  => write!(f, "{:#06X}", v),    // 0x5A4D
            Value::Dword(v) => write!(f, "{:#010X}", v),   // 0x00000080
            Value::Qword(v) => write!(f, "{:#018X}", v),   // 0x0000000140000000
            Value::Bytes { offset, len } => write!(f, "[{} octets @ {:#X}]", len, offset),
        }
    }
}

// #############################################################################
// ###############################################################
// ###################### FUNCS

pub fn parse_part(data: &[u8], base: usize, name: &'static str, layout: &[FieldDef]) -> Option<Part> {
    let mut fields = Vec::with_capacity(layout.len());

    for def in layout {
        let offset = base.checked_add(def.offset)?;
        let val = match def.kind {
            Kind::Byte => Value::Byte(read_u8(data, offset)?),
            Kind::Word => Value::Word(read_u16(data, offset)?),
            Kind::Dword => Value::Dword(read_u32(data, offset)?),
            Kind::Qword => Value::Qword(read_u64(data, offset)?),
            Kind::Bytes(len) => {
                data.get(offset..offset.checked_add(len)?)?;
                Value::Bytes { offset, len }
            }
        };
        fields.push((def.name, val));
    }
    Some(Part { name, offset: base, fields })
}
