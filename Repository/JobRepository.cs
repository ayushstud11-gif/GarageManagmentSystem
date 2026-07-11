using GarageManagementSystem.Interfaces;
using GarageManagementSystem.Models;

namespace GarageManagementSystem.Repositories
{
    public class JobRepository : IJobRepository
    {
        public List<Job> GetAllJobs()
        {
            return new List<Job>();
        }

        public Job GetJobById(int id)
        {
            return new Job();
        }

        public Job AddJob(Job job)
        {
            return job;
        }

        public Job UpdateJob(Job job)
        {
            return job;
        }

        public Job DeleteJob(int id)
        {
            return new Job();
        }
    }
}