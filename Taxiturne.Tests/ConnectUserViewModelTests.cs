using Xunit;
using Moq;
using Taxiturne.ViewModel;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.Tests
{
    public class ConnectUserViewModelTests
    {
        [Fact]
        public void Connect_WithValidCredentials_ShouldNavigateAndSetSession()
        {
            var mockUserDAL = new Mock<IUserDAL>();
            var mockNavigation = new Mock<INavigationService>();
            var mockSession = new Mock<IUserSessionService>();

            var fakeUser = new User { Username = "hsarrazin", Prenom = "Hélène", Role = "Administrateur" };

            mockUserDAL.Setup(dal => dal.FindByUsernameAndPassword("hsarrazin", "password123"))
                       .Returns(fakeUser);

            var viewModel = new ConnectUserViewModel(mockUserDAL.Object, mockNavigation.Object, mockSession.Object)
            {
                Username = "hsarrazin",
                Password = "password123"
            };

            viewModel.ConnectCommand.Execute(null);

            mockSession.VerifySet(s => s.ConnectedUser = fakeUser, Times.Once);
            mockNavigation.Verify(n => n.NavigateTo<HomeViewModel>(), Times.Once);
        }

        [Fact]
        public void Connect_WithInvalidCredentials_ShouldShowError()
        {
            var mockUserDAL = new Mock<IUserDAL>();
            var mockNavigation = new Mock<INavigationService>();
            var mockSession = new Mock<IUserSessionService>();

            mockUserDAL.Setup(dal => dal.FindByUsernameAndPassword("mauvaisuser", "mauvaismdp"))
                       .Returns((User?)null);

            var viewModel = new ConnectUserViewModel(mockUserDAL.Object, mockNavigation.Object, mockSession.Object)
            {
                Username = "mauvaisuser",
                Password = "mauvaismdp"
            };

            viewModel.ConnectCommand.Execute(null);

            mockSession.VerifySet(s => s.ConnectedUser = It.IsAny<User>(), Times.Never);
            Assert.True(viewModel.HasErrors);
        }

        [Fact]
        public void Username_WhenEmpty_ShouldDisableConnectCommand()
        {
            var mockUserDAL = new Mock<IUserDAL>();
            var mockNavigation = new Mock<INavigationService>();
            var mockSession = new Mock<IUserSessionService>();

            var viewModel = new ConnectUserViewModel(mockUserDAL.Object, mockNavigation.Object, mockSession.Object)
            {
                Username = "",
                Password = "password123"
            };

            Assert.False(viewModel.ConnectCommand.CanExecute(null));
        }

        [Fact]
        public void Username_WhenTooShort_ShouldHaveValidationError()
        {
            var mockUserDAL = new Mock<IUserDAL>();
            var mockNavigation = new Mock<INavigationService>();
            var mockSession = new Mock<IUserSessionService>();

            var viewModel = new ConnectUserViewModel(mockUserDAL.Object, mockNavigation.Object, mockSession.Object)
            {
                Username = "a"
            };

            Assert.False(viewModel.ConnectCommand.CanExecute(null));
            Assert.True(viewModel.HasErrors);
        }

        [Fact]
        public void Password_WhenEmpty_ShouldDisableConnectCommand()
        {
            var mockUserDAL = new Mock<IUserDAL>();
            var mockNavigation = new Mock<INavigationService>();
            var mockSession = new Mock<IUserSessionService>();

            var viewModel = new ConnectUserViewModel(mockUserDAL.Object, mockNavigation.Object, mockSession.Object)
            {
                Username = "hsarrazin",
                Password = ""
            };

            Assert.False(viewModel.ConnectCommand.CanExecute(null));
        }

        [Fact]
        public void Connect_WithUppercaseUsername_ShouldSucceedDueToNormalization()
        {
            var mockUserDAL = new Mock<IUserDAL>();
            var mockNavigation = new Mock<INavigationService>();
            var mockSession = new Mock<IUserSessionService>();

            var fakeUser = new User { Username = "hsarrazin", Prenom = "Hélène", Role = "Administrateur" };

            mockUserDAL.Setup(dal => dal.FindByUsernameAndPassword("hsarrazin", "password123"))
                       .Returns(fakeUser);

            var viewModel = new ConnectUserViewModel(mockUserDAL.Object, mockNavigation.Object, mockSession.Object)
            {
                Username = "  Hsarrazin  ",
                Password = "password123"
            };

            viewModel.ConnectCommand.Execute(null);

            mockSession.VerifySet(s => s.ConnectedUser = fakeUser, Times.Once);
            mockNavigation.Verify(n => n.NavigateTo<HomeViewModel>(), Times.Once);
        }
    }
}