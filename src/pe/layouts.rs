/* ************************************************************************** */
/*                                                                            */
/*                                                        :::      ::::::::   */
/*   layouts.rs                                         :+:      :+:    :+:   */
/*                                                    +:+ +:+         +:+     */
/*   By: tsignori@student.42perpignan.fr            +#+  +:+       +#+        */
/*                                                +#+#+#+#+#+   +#+           */
/*   Created: 2026/12/03 22:35:44 by tsignori          #+#    #+#             */
/*   Updated: 2026/12/04 22:07:20 by tsignori         ###   ########.fr       */
/*                                                                            */
/* ************************************************************************** */

use crate::core::part::{
    FieldDef,
    Kind,
};

pub const DIRECTORY_NAMES: [&str; 16] = [
    "Export", "Import", "Resource", "Exception", "Certificate", "Base Relocation",
    "Debug", "Architecture", "Global Ptr", "TLS", "Load Config", "Bound Import",
    "IAT", "Delay Import", "CLR Runtime Header", "Reserved",
];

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

layout!(pe_signature, size=4, {
    field!(SIGNATURE, "Signature", 0x00, Kind::Dword),
});

layout!(file_header, size = 20, {
    field!(MACHINE, "Machine", 0x00, Kind::Word),
    field!(NUMBER_OF_SECTIONS, "NumberOfSections", 0x02, Kind::Word),
    field!(TIME_DATA_STAMP, "TimeDataStamp", 0x04, Kind::Dword),
    field!(PTR_TO_SYM_TABLE, "PointerToSymbolsTable", 0x08, Kind::Dword),
    field!(NUMBER_OF_SYMBOLS, "NumberOfSymbols", 0x0C, Kind::Dword),
    field!(OPT_HEADER_SIZE, "SizeOfOptionalHeader", 0x10, Kind::Word),
    field!(CHARACTERISTICS, "Characteristics", 0x12, Kind::Word)
});

layout!(is_32_or_64, size = 4, {
    field!(MAGIC, "Magic", 0x00, Kind::Word),
});

layout!(optional_header_32, size = 96, {
    field!(MAGIC, "Magic", 0x00, Kind::Word),
    field!(MAJOR_LINKER_VERSION, "MajorLinkerVersion", 0x02, Kind::Byte),
    field!(MINOR_LINKER_VERSION, "MinorLinkerVersion", 0x03, Kind::Byte),
    field!(SIZE_OF_CODE, "SizeOfCode", 0x04, Kind::Dword),
    field!(SIZEOF_INIT_DATA, "SizeOfInitializedData", 0x08, Kind::Dword),
    field!(SIZEOF_UNINIT_DATA, "SizeOfUnitializedData", 0x0C, Kind::Dword),
    field!(ENTRY_POINT_ADDR, "AddressOfEntryPoint", 0x10, Kind::Dword),
    field!(BASE_OF_CODE, "BaseOfCode", 0x14, Kind::Dword),
    field!(BASE_OF_DATA, "BaseOfData", 0x18, Kind::Dword),
    field!(IMAGE_BASE, "ImageBase", 0x1C, Kind::Dword),
    field!(SECTION_ALIGNMENT, "SectionAlignment",0x20, Kind::Dword),
    field!(FILE_ALIGNMENT, "FileAlignment", 0x24, Kind::Dword),
    field!(MAJOR_OS_VERSION, "MajorOperatingSystemVersion", 0x28, Kind::Word),
    field!(MINOR_OS_VERSION, "MinorOperatingSystemVersion", 0x2A, Kind::Word),
    field!(MAJOR_IMG_VERSION, "MajorImageVersion", 0x2C, Kind::Word),
    field!(MINOR_IMG_VERSION, "MinorImageVersion", 0x2E, Kind::Word),
    field!(MAJOR_SUBSYS_VERSION, "MajorSubsystemVersion", 0x30, Kind::Word),
    field!(MINOR_SUBSYS_VERSION, "MinorSubsystemVersion", 0x32, Kind::Word),
    field!(WIN32_VERSION_VAL, "Win32VersionValue", 0x034, Kind::Dword),
    field!(SIZEOF_IMG, "SizeOfImage", 0x38, Kind::Dword),
    field!(SIZEOF_HEADERS, "SizeOfHeaders", 0x3C, Kind::Dword),
    field!(CHECKSUM, "CHECKSUM", 0x40, Kind::Dword),
    field!(SUBSYS, "Subsystem", 0x44, Kind::Word),
    field!(DLL_CHARACS, "DllCharacteristics", 0x46, Kind::Word),
    field!(SIZEOF_STACK_RESERVE, "SizeOfStackReserve", 0x48, Kind::Dword),
    field!(SIZEOF_STACK_COMMIT, "SizeOfStackCommit", 0x4C, Kind::Dword),
    field!(SIZEOF_HEAP_RESERVE, "SizeOfHeapReserve", 0x50, Kind::Dword),
    field!(SIZEOF_HEAP_COMMIT, "SizeOfHeapCommit", 0x54, Kind::Dword),
    field!(LOADER_FLAGS, "LoaderFlags", 0x58, Kind::Dword),
    field!(RVA_NUM_AND_SIZES, "NumberOfRvaAndSizes", 0x5C, Kind::Dword),
});

layout!(optional_header_64, size = 112, {
    field!(MAGIC, "Magic", 0x00, Kind::Word),
    field!(MAJOR_LINKER_VERSION, "MajorLinkerVersion", 0x02, Kind::Byte),
    field!(MINOR_LINKER_VERSION, "MinorLinkerVersion", 0x03, Kind::Byte),
    field!(SIZE_OF_CODE, "SizeOfCode", 0x04, Kind::Dword),
    field!(SIZEOF_INIT_DATA, "SizeOfInitializedData", 0x08, Kind::Dword),
    field!(SIZEOF_UNINIT_DATA, "SizeOfUnitializedData", 0x0C, Kind::Dword),
    field!(ENTRY_POINT_ADDR, "AddressOfEntryPoint", 0x10, Kind::Dword),
    field!(BASE_OF_CODE, "BaseOfCode", 0x14, Kind::Dword),
    field!(IMAGE_BASE, "ImageBase", 0x18, Kind::Qword),
    field!(SECTION_ALIGNEMENT, "SectionAlignement",0x20, Kind::Dword),
    field!(FILE_ALIGNEMENT, "FileAlignement", 0x24, Kind::Dword),
    field!(MAJOR_OS_VERSION, "MajorOperatingSystemVersion", 0x28, Kind::Word),
    field!(MINOR_OS_VERSION, "MinorOperatingSystemVersion", 0x2A, Kind::Word),
    field!(MAJOR_IMG_VERSION, "MajorImageVersion", 0x2C, Kind::Word),
    field!(MINOR_IMG_VERSION, "MinorImageVersion", 0x2E, Kind::Word),
    field!(MAJOR_SUBSYS_VERSION, "MajorSubsystemVersion", 0x30, Kind::Word),
    field!(MINOR_SUBSYS_VERSION, "MinorSubsystemVersion", 0x32, Kind::Word),
    field!(WIN32_VERSION_VAL, "Win32VersionValue", 0x034, Kind::Dword),
    field!(SIZEOF_IMG, "SizeOfImage", 0x38, Kind::Dword),
    field!(SIZEOF_HEADERS, "SizeOfHeaders", 0x3C, Kind::Dword),
    field!(CHECKSUM, "CHECKSUM", 0x40, Kind::Dword),
    field!(SUBSYS, "Subsystem", 0x44, Kind::Word),
    field!(DLL_CHARACS, "DllCharacteristics", 0x46, Kind::Word),
    field!(SIZEOF_STACK_RESERVE, "SizeOfStackReserve", 0x48, Kind::Qword),
    field!(SIZEOF_STACK_COMMIT, "SizeOfStackCommit", 0x50, Kind::Qword),
    field!(SIZEOF_HEAP_RESERVE, "SizeOfHeapReserve", 0x58, Kind::Qword),
    field!(SIZEOF_HEAP_COMMIT, "SizeOfHeapCommit", 0x60, Kind::Qword),
    field!(LOADER_FLAGS, "LoaderFlags", 0x68, Kind::Dword),
    field!(RVA_NUM_AND_SIZES, "NumberOfRvaAndSizes", 0x6C, Kind::Dword),
});

layout!(data_directory, size = 8, {
    field!(VIRTUAL_ADDRESS, "VirtualAddress", 0x00, Kind::Dword),
    field!(DATA_SIZE, "Size", 0x04, Kind::Dword),
});

layout!(section_header, size = 40, {
    field!(SECTION_NAME, "Name", 0x00, Kind::Bytes(8)),
    field!(VIRTUAL_SIZE, "VirtualSize", 0x08, Kind::Dword),
    field!(VIRTUAL_ADDRESS, "VirtualAddress", 0x0C, Kind::Dword),
    field!(SIZEOF_RAW_DATA, "SizeOfRawData", 0x10, Kind::Dword),
    field!(PTR_TO_RAW_DATA, "PointerToRawData", 0x14, Kind::Dword),
    field!(PTR_TO_RELOCS, "PointerToRelocations", 0x18, Kind::Dword),
    field!(PTR_TO_LINE_NUMS, "PointerToLinenumbers", 0x1C, Kind::Dword),
    field!(NUM_OF_RELOCS, "NumberOfRelocations", 0x20, Kind::Word),
    field!(NUM_OF_LINE_NUMS, "NumberOfLinenumbers", 0x22, Kind::Word),
    field!(CHARACTERISTICS, "Characteristics", 0x24, Kind::Dword),
});

layout!(cli_header, size = 72, {
    field!(CB, "cb", 0x00, Kind::Dword),
    field!(MAJOR_RUNTIME_VERSION, "MajorRuntimeVersion", 0x04,  Kind::Word),
    field!(MINOR_RUNTIME_VERSION, "MinorRuntimeVersion", 0x06, Kind::Word),
    field!(MD_RVA, "MetaDataRVA", 0x08, Kind::Dword),
    field!(MD_SIZE, "MetaDataSize", 0x0C, Kind::Dword),
    field!(FLAGS, "Flags", 0x10, Kind::Dword),
    field!(ENTRYPOINT_TOKEN, "EntryPointToken", 0x14, Kind::Dword),
    field!(RSRCS_RVA, "ResourcesRVA", 0x18, Kind::Dword),
    field!(RSRCS_SIZE, "ResourcesSize", 0x1C, Kind::Dword),
    field!(STRONG_NAME_SIG_RVA, "StrongNameSignatureRVA", 0x20, Kind::Dword),
    field!(STRONG_NAME_SIG_SIZE, "StrongNameSignatureSize", 0x24, Kind::Dword),
    field!(CODE_MANAGER_TABLE_RVA, "CodeManagerTableRVA", 0x28, Kind::Dword),
    field!(CODE_MANAGER_TAVLE_SIZE, "CodeManagerTableSize", 0x2C, Kind::Dword),
    field!(VTABLE_FIXUPS_RVA, "VTableFixupsRVA", 0x30, Kind::Dword),
    field!(VTABLE_FIXUPS_SIZE, "VTableFixupsSize", 0x34, Kind::Dword),
    field!(EXPORT_ADDR_TABLE_JMP_RVA, "ExportAddressTableJumpsRVA", 0x38, Kind::Dword),
    field!(EXPORT_ADDR_TABLE_JMP_SIZE, "ExportAddressTableJumpSize", 0x3C, Kind::Dword),
    field!(MANAGED_NATICE_HDR_RVA, "ManagedNativeHeaderRVA", 0x40, Kind::Dword),
    field!(MANAGED_NATICE_HDR_SIZE, "ManagedNativeHeaderSize", 0x44, Kind::Dword),
});

layout!(metadata_root, size = 16, {
    field!(SIGNATURE, "Signature", 0x00, Kind::Dword),
    field!(MAJOR_VERSION, "MajorVersion", 0x04, Kind::Word),
    field!(MINOR_VERSION, "MinorVersion", 0x06, Kind::Word),
    field!(RESERVED, "Reserved", 0x08, Kind::Dword),
    field!(LENGTH, "Length", 0xC, Kind::Dword),
});

layout!(metadata_root_tail, size = 4, {
    field!(FLAGS, "Flags", 0x00, Kind::Word),
    field!(STREAMS, "Streams", 0x02, Kind::Word),
});

layout!(stream_header, size = 8, {
    field!(OFFSET, "Offset", 0x00, Kind::Dword),
    field!(STREAM_SIZE, "Size", 0x04, Kind::Dword),
});
