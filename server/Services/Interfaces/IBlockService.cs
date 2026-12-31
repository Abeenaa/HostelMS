using HostelManagementSystem.DTOs.Blocks;

namespace HostelManagementSystem.Services.Interfaces;

public interface IBlockService
{
    Task<List<BlockResponseDto>> GetAllBlocksAsync(int? hostelId = null);
    Task<BlockResponseDto?> GetBlockByIdAsync(int blockId);
    Task<BlockResponseDto> CreateBlockAsync(BlockRequestDto request);
    Task<BlockResponseDto?> UpdateBlockAsync(int blockId, BlockRequestDto request);
}
