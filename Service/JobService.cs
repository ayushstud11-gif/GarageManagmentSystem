using GarageManagementSystem.Models;
using GarageManagementSystem.Repositories;

namespace GarageManagementSystem.Services
{
    public class JobService
    {
        JobRepository repository = new JobRepository();

        public List<Job> GetAllJobs()
        {
            return repository.GetAllJobs();
        }

        public Job GetJobById(int id)
        {
            return repository.GetJobById(id);
        }

        public Job AddJob(Job job)
        {
            return repository.AddJob(job);
        }

        public Job UpdateJob(Job job)
        {
            return repository.UpdateJob(job);
        }

        public Job DeleteJob(int id)
        {
            return repository.DeleteJob(id);
        }
    }
}