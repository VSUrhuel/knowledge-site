using Lurnyx.Services.ServiceModels;

namespace Lurnyx.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for the Resource Material service layer.
    /// </summary>
    public interface IResourceMaterialService
    {
        /// <summary>
        /// Adds a new resource material to a topic, including uploading the associated file.
        /// </summary>
        /// <param name="model">The view model containing the new resource material's data and file.</param>
        Task AddResourceMaterialAsync(ResourceMaterialViewModel model);

        /// <summary>
        /// Retrieves a single resource material by its ID.
        /// </summary>
        /// <param name="id">The ID of the resource material.</param>
        /// <returns>The resource material view model.</returns>
        Task<ResourceMaterialViewModel> GetResourceMaterialByIdAsync(int id);

        /// <summary>
        /// Retrieves all resource materials for a specific topic.
        /// </summary>
        /// <param name="topicId">The ID of the parent topic.</param>
        /// <returns>A list of resource material view models.</returns>
        Task<List<ResourceMaterialViewModel>> GetResourceMaterialsByTopicIdAsync(int topicId);

        /// <summary>
        /// Deletes a resource material, including its associated file from storage.
        /// </summary>
        /// <param name="id">The ID of the resource material to delete.</param>
        Task DeleteResourceMaterialAsync(int id);
    }
}
