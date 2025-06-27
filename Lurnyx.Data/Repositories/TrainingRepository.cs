using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Data.Repositories
{
    public class TrainingRepository : BaseRepository, ITrainingRepository
    {
        public TrainingRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IQueryable<Training> GetTrainings()
        {
            return this.GetDbSet<Training>()
                           .Where(t => t.DeletedAt == null);
        }

        public IQueryable<Training> GetTrainingsWithDetails()
        {
            return this.GetDbSet<Training>()
                           .Where(t => t.DeletedAt == null)
                           .Include(t => t.TrainingCategory)
                           .Include(t => t.CreatedByUser)
                           .Include(t => t.UpdatedByUser)
                           .Include(t => t.Topics);
        }

        public Training GetTrainingById(int id)
        {
            return this.GetDbSet<Training>()
                           .Where(t => t.Id == id && t.DeletedAt == null)
                           .FirstOrDefault() ?? throw new InvalidOperationException(Resources.Messages.Errors.TrainingDoesNotExist);
        }

        public Training GetTrainingByIdWithDetails(int id)
        {
            return this.GetDbSet<Training>()
                           .Where(t => t.Id == id && t.DeletedAt == null)
                           .Include(t => t.TrainingCategory)
                           .Include(t => t.CreatedByUser)
                           .Include(t => t.UpdatedByUser)
                           .Include(t => t.Topics)
                           .FirstOrDefault() ?? throw new InvalidOperationException(Resources.Messages.Errors.TrainingDoesNotExist);
        }

        public void AddTraining(Training training)
        {
            this.GetDbSet<Training>().Add(training);
        }

        public bool TrainingExists(string title)
        {
            return this.GetDbSet<Training>().Any(t => (t.Title.ToLower()).Equals(title.ToLower()));
        }

        public void UpdateTraining(Training training)
        {
            this.GetDbSet<Training>().Update(training);
        }

        public void DeleteTraining(int trainingId, int currentUserId)
        {
            var existingTraining = GetTrainingById(trainingId); 
            existingTraining.DeletedAt = DateTime.UtcNow;
            existingTraining.DeletedBy = currentUserId;
            existingTraining.UpdatedAt = DateTime.UtcNow;
            existingTraining.UpdatedBy = currentUserId;
            this.GetDbSet<Training>().Update(existingTraining);
        }
    }
}