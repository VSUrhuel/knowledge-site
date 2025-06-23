using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Data.Models;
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
            var trainings = this.GetDbSet<Training>();
            return trainings.Where(t => t.DeletedAt == null);
        }

        public Training GetTrainingById(int id)
        {
            return this.GetDbSet<Training>().FirstOrDefault(t => (t.Id == id && t.DeletedAt == null)) ?? throw new InvalidOperationException(Resources.Messages.Errors.TrainingDoesNotExist);
        }

        public void AddTraining(Training training)
        {
            this.GetDbSet<Training>().Add(training);
        }

        public bool TrainingExists(string title)
        {
            return this.GetDbSet<Training>().Any(t => (t.Title.ToLower().Trim()).Equals(title.ToLower().Trim()));
        }

        public void UpdateTraining(Training training)
        {
            this.GetDbSet<Training>().Update(training);
        }

        public void DeleteTraining(int trainingId, int currentUserId)
        {
            var existingTraining = GetTrainingById(trainingId);
            var userDeletedBy = this.GetDbSet<User>().FirstOrDefault(u => u.Id == currentUserId);
            existingTraining.DeletedAt = DateTime.UtcNow;
            existingTraining.DeletedBy = currentUserId;
            existingTraining.UpdatedAt = DateTime.UtcNow;
            existingTraining.UpdatedBy = currentUserId;
            existingTraining.DeletedByUser = userDeletedBy;
            existingTraining.UpdatedByUser = userDeletedBy;
            this.GetDbSet<Training>().Update(existingTraining);
        }
    }
}