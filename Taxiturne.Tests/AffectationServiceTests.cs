using Moq;
using Xunit;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services;

namespace Taxiturne.Tests
{
    public class AffectationServiceTests
    {
        private readonly Mock<ICourseDAL> _mockCourseDal;
        private readonly Mock<IChauffeurDAL> _mockChauffeurDal;
        private readonly AffectationService _service;

        public AffectationServiceTests()
        {
            _mockCourseDal = new Mock<ICourseDAL>();
            _mockChauffeurDal = new Mock<IChauffeurDAL>();

            _service = new AffectationService(_mockCourseDal.Object, _mockChauffeurDal.Object);
        }

    }
}