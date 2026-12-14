using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Web.Areas.Admin.Controllers;

namespace UTB.SportTeam.Tests
{
    /// <summary>
    /// Unit testy pro PlayerController v administraci.
    /// Sluzby (ktere pracuji s repozitarem/DB) jsou nahrazeny mockem (Moq).
    /// </summary>
    public class PlayerControllerTests
    {
        private readonly Mock<IPlayerService> playerServiceMock = new Mock<IPlayerService>();
        private readonly Mock<ITeamService> teamServiceMock = new Mock<ITeamService>();
        private readonly Mock<IFileUploadService> fileUploadServiceMock = new Mock<IFileUploadService>();

        private PlayerController CreateController()
        {
            teamServiceMock.Setup(s => s.GetAll()).Returns(new List<Team> { new Team { Id = 1, Name = "Test tým", Sport = "Fotbal" } });

            PlayerController controller = new PlayerController(
                playerServiceMock.Object,
                teamServiceMock.Object,
                fileUploadServiceMock.Object,
                NullLogger<PlayerController>.Instance);

            // controller potrebuje HttpContext (User) a TempData (zpravy po ulozeni)
            DefaultHttpContext httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
            return controller;
        }

        private static Player CreatePlayer()
        {
            return new Player
            {
                Id = 0,
                FirstName = "Karel",
                LastName = "Novák",
                DateOfBirth = new DateTime(2000, 1, 1),
                JerseyNumber = 7,
                Position = PlayerPosition.Forward,
                TeamId = 1
            };
        }

        [Fact]
        public void Index_VraciViewSeSeznamemHracu()
        {
            List<Player> players = new List<Player> { CreatePlayer(), CreatePlayer() };
            playerServiceMock.Setup(s => s.GetAll()).Returns(players);
            PlayerController controller = CreateController();

            IActionResult result = controller.Index();

            ViewResult view = Assert.IsType<ViewResult>(result);
            IList<Player> model = Assert.IsAssignableFrom<IList<Player>>(view.Model);
            Assert.Equal(2, model.Count);
        }

        [Fact]
        public async Task Create_PlatnyHrac_UlozihoAPresmeruje()
        {
            Player player = CreatePlayer();
            playerServiceMock.Setup(s => s.IsJerseyNumberTaken(player)).Returns(false);
            PlayerController controller = CreateController();

            IActionResult result = await controller.Create(player, null);

            RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
            playerServiceMock.Verify(s => s.Create(player), Times.Once);
        }

        [Fact]
        public async Task Create_ObsazeneCisloDresu_VratiFormularANeulozi()
        {
            Player player = CreatePlayer();
            playerServiceMock.Setup(s => s.IsJerseyNumberTaken(player)).Returns(true);
            PlayerController controller = CreateController();

            IActionResult result = await controller.Create(player, null);

            Assert.IsType<ViewResult>(result);
            Assert.False(controller.ModelState.IsValid);
            Assert.True(controller.ModelState.ContainsKey(nameof(Player.JerseyNumber)));
            playerServiceMock.Verify(s => s.Create(It.IsAny<Player>()), Times.Never);
        }

        [Fact]
        public void Edit_NeexistujiciHrac_VratiNotFound()
        {
            playerServiceMock.Setup(s => s.GetById(99)).Returns((Player?)null);
            PlayerController controller = CreateController();

            IActionResult result = controller.Edit(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_PlatnyHrac_UpraviHo()
        {
            Player player = CreatePlayer();
            player.Id = 5;
            playerServiceMock.Setup(s => s.IsJerseyNumberTaken(player)).Returns(false);
            PlayerController controller = CreateController();

            IActionResult result = await controller.Edit(player, null);

            Assert.IsType<RedirectToActionResult>(result);
            playerServiceMock.Verify(s => s.Edit(player), Times.Once);
        }

        [Fact]
        public void Delete_ExistujiciHrac_SmazeAPresmeruje()
        {
            playerServiceMock.Setup(s => s.Delete(3)).Returns(true);
            PlayerController controller = CreateController();

            IActionResult result = controller.Delete(3);

            Assert.IsType<RedirectToActionResult>(result);
            playerServiceMock.Verify(s => s.Delete(3), Times.Once);
        }

        [Fact]
        public void Delete_NeexistujiciHrac_VratiNotFound()
        {
            playerServiceMock.Setup(s => s.Delete(99)).Returns(false);
            PlayerController controller = CreateController();

            IActionResult result = controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
