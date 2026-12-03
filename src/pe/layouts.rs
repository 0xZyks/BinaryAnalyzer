/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   layouts.rs                                         :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/03 22:35:44 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/03 23:13:43 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use crate::core::part::{
    FieldDef,
    Kind,
};

macro_rules! layout {
    (
        $module:ident, size = $size:expr, {
            $(field!($const_name:ident, $name:literal, $offset:expr, $kind:expr)),* $(,)?
        }
    ) => {
        pub mod $module {
            use $crate::core::part::{FieldDef, Kind};
            pub const SIZE: usize = $size;
            $( field!($const_name, $name, $offset, $kind); )*
            pub const LAYOUT: &[FieldDef] = &[ $( $const_name ),* ];
        }
    };
}

macro_rules! field {
    ($const_name:ident, $name:literal, $offset:expr, $kind:expr) => {
        pub const $const_name: FieldDef = FieldDef {
            name: $name,
            offset: $offset,
            kind: $kind,
        };
    };
}

layout!(dos_header, size = 64, {
    field!(E_MAGIC, "e_magic", 0x00, Kind::Word),
    field!(E_CBLP, "e_cblp", 0x02, Kind::Word),
    field!(E_CP, "e_cp", 0x04, Kind::Word),
    field!(E_CRLC, "e_crlc", 0x06, Kind::Word),
    field!(E_CPARHDR, "e_cparhdr", 0x08, Kind::Word),
    field!(E_MINALLOC, "e_minalloc", 0x0A, Kind::Word),
    field!(E_MAXALLOC, "e_maxalloc", 0x0C, Kind::Word),
    field!(E_SS, "e_ss", 0x0E, Kind::Word),
    field!(E_SP, "e_sp", 0x10, Kind::Word),
    field!(E_CSUM, "e_csum", 0x12, Kind::Word),
    field!(E_IP, "e_ip", 0x14, Kind::Word),
    field!(E_CS, "e_cs", 0x16, Kind::Word),
    field!(E_LFARLC, "e_lfarlc", 0x18, Kind::Word),
    field!(E_OVNO, "e_ovno", 0x1A, Kind::Word),
    field!(E_RES, "e_res", 0x1C, Kind::Bytes(8)),
    field!(E_OEMID, "e_oemid", 0x24, Kind::Word),
    field!(E_OEMINFO, "e_oeminfo", 0x26, Kind::Word),
    field!(E_RES2, "e_res2", 0x28, Kind::Bytes(20)),
    field!(E_LFANEW, "e_lfanew", 0x3C, Kind::Dword),
});
