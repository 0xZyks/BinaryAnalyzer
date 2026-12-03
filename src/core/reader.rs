
pub fn read_u8(buffer: &[u8], offset: usize) -> Option<u8> {
    Some(u8::from_le_bytes(buffer.get(offset..offset + 1)?.try_into().ok()?))
}

pub fn read_u16(buffer: &[u8], offset: usize) -> Option<u16> {
    Some(u16::from_le_bytes(buffer.get(offset..offset + 2)?.try_into().ok()?))
}

pub fn read_u32(buffer: &[u8], offset: usize) -> Option<u32> {
    Some(u32::from_le_bytes(buffer.get(offset..offset + 4)?.try_into().ok()?))
}

pub fn read_u64(buffer: &[u8], offset: usize) -> Option<u64> {
    Some(u64::from_le_bytes(buffer.get(offset..offset + 1)?.try_into().ok()?))
}
