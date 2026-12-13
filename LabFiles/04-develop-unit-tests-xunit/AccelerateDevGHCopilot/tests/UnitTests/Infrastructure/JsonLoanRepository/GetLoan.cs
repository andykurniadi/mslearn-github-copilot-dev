using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class GetLoanTest
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly JsonLoanRepository _jsonLoanRepository;
    private readonly IConfiguration _configuration;
    private readonly JsonData _jsonData;

    public GetLoanTest()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();
        string jsonDirectory = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory, "..", "..", "..", "..", "..",
            "src", "Library.Console", "Json"));
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JsonPaths:Authors"] = Path.Combine(jsonDirectory, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(jsonDirectory, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(jsonDirectory, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(jsonDirectory, "Patrons.json"),
                ["JsonPaths:Loans"] = Path.Combine(jsonDirectory, "Loans.json")
            })
            .Build();
        _jsonData = new JsonData(_configuration);
        _jsonLoanRepository = new JsonLoanRepository(_jsonData);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns the matching loan when found")]
    public async Task GetLoan_ReturnsLoanWhenFound()
    {
        const int loanId = 1;
        var expectedLoan = new Loan { Id = loanId };
        _mockLoanRepository.GetLoan(loanId).Returns(expectedLoan);

        Loan? arrangedLoan = await _mockLoanRepository.GetLoan(loanId);
        Loan? actualLoan = await _jsonLoanRepository.GetLoan(loanId);

        Assert.NotNull(actualLoan);
        Assert.Equal(expectedLoan.Id, actualLoan?.Id);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null when the loan is not found")]
    public async Task GetLoan_ReturnsNullWhenNotFound()
    {
        const int loanId = 999;
        _mockLoanRepository.GetLoan(loanId).Returns((Loan?)null);

        Loan? actualLoan = await _jsonLoanRepository.GetLoan(loanId);

        Assert.Null(actualLoan);
    }
}

