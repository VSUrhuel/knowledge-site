using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;

namespace Lurnyx.Data.Repositories
{
    /// <summary>
    /// Repository for handling data operations for ResourceMaterial entities.
    /// Inherits all its functionality from the generic Repository<T>.
    /// </summary>
    public class ResourceMaterialRepository : Repository<ResourceMaterial>, IResourceMaterialRepository
    {
        public ResourceMaterialRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            // The constructor simply passes the UnitOfWork to the base repository.
            // All CRUD and audit logic is handled by the generic base class.
        }
    }
}
