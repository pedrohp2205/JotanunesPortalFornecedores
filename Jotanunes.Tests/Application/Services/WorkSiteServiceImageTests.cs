using AutoMapper;
using Jotanunes.Application.DTOs.WorkSites;
using Jotanunes.Application.Interfaces;
using Jotanunes.Application.Services;
using Jotanunes.Domain.Entities;
using Jotanunes.Domain.Exceptions;
using Jotanunes.Domain.Interfaces;
using Moq;

namespace Jotanunes.Tests.Application.Services;

public class WorkSiteServiceImageTests
{
    private const string PreviousKey = "work-sites/images/anterior";

    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IWorkSiteRepository> _workSites = new();
    private readonly Mock<IDocumentStorageService> _storage = new();
    private readonly WorkSite _workSite = new("Alta Vista") { Id = 3 };
    private readonly WorkSiteService _service;

    public WorkSiteServiceImageTests()
    {
        _workSite.SetImage(PreviousKey, "image/png");

        _unitOfWork.SetupGet(u => u.WorkSiteRepository).Returns(_workSites.Object);
        _workSites.Setup(w => w.GetById(3)).ReturnsAsync(_workSite);

        _service = new WorkSiteService(new Mock<IMapper>().Object, _unitOfWork.Object, _storage.Object);
    }

    private static MemoryStream Jpeg() => new([0xFF, 0xD8, 0xFF, 0xE0]);

    private void VerifyDeleted(string key, Times times) =>
        _storage.Verify(s => s.DeleteAsync(key, It.IsAny<CancellationToken>()), times);

    [Fact]
    public async Task Should_Replace_Image_And_Delete_The_Previous_File()
    {
        await _service.SetImage(3, Jpeg());

        Assert.NotEqual(PreviousKey, _workSite.ImageStorageKey);
        Assert.Equal("image/jpeg", _workSite.ImageContentType);
        _storage.Verify(s => s.UploadAsync(_workSite.ImageStorageKey!, It.IsAny<Stream>(), "image/jpeg", It.IsAny<CancellationToken>()), Times.Once);
        VerifyDeleted(PreviousKey, Times.Once());
    }

    [Fact]
    public async Task Should_Discard_Only_The_New_File_When_Saving_Fails()
    {
        _unitOfWork.Setup(u => u.SaveChangesAsync()).ThrowsAsync(new InvalidOperationException());

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.SetImage(3, Jpeg()));

        VerifyDeleted(_workSite.ImageStorageKey!, Times.Once());
        VerifyDeleted(PreviousKey, Times.Never());
    }

    [Fact]
    public async Task Should_Not_Fail_When_The_Previous_File_Cannot_Be_Deleted()
    {
        _storage.Setup(s => s.DeleteAsync(PreviousKey, It.IsAny<CancellationToken>())).ThrowsAsync(new IOException());

        await _service.SetImage(3, Jpeg());

        Assert.NotEqual(PreviousKey, _workSite.ImageStorageKey);
    }

    [Fact]
    public async Task Should_Keep_Current_Image_When_The_New_One_Is_Invalid()
    {
        await Assert.ThrowsAsync<JotanunesException>(() => _service.SetImage(3, new MemoryStream("%PDF-1.7"u8.ToArray())));

        Assert.Equal(PreviousKey, _workSite.ImageStorageKey);
        _storage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Should_Keep_Image_And_Not_Rewrite_All_Columns_When_Updating()
    {
        await _service.Update(3, new WorkSiteUpdateDto { Name = "Novo nome", RenewalPeriodDays = 15 });

        Assert.Equal(PreviousKey, _workSite.ImageStorageKey);
        Assert.Equal("image/png", _workSite.ImageContentType);
        _workSites.Verify(w => w.Update(It.IsAny<WorkSite>()), Times.Never);
    }

    [Fact]
    public async Task Should_Not_Create_Work_Site_With_Invalid_Image()
    {
        await Assert.ThrowsAsync<JotanunesException>(() =>
            _service.Create(new WorkSiteCreateDto { Name = "Aurora" }, new MemoryStream("%PDF-1.7"u8.ToArray())));

        _workSites.Verify(w => w.Add(It.IsAny<WorkSite>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
