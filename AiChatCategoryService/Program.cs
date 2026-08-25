using FluentValidation;
using LocalAiLibrary.AiLibrary.AI_Models;
using LocalAiLibrary.AiLibrary.CategoryClassification;
using LocalAiLibrary.AiLibrary.CategoryClassification.Models;
using LocalAiLibrary.AiLibrary.Network;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Utilities.Network;
using Utilities.Repo;

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory()) 
    .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true) 
    .Build();

var services = new ServiceCollection();

services.Configure<AiConfig>(config.GetSection("AI-Config"));
services.Configure<AiChatCategoryConfig>(config.GetSection("AI-ChatCategory"));

services.AddValidatorsFromAssembly(typeof(AiNetworkManager).Assembly);

services.AddTransient<INetwork, Network>();
services.AddTransient<IAiNetwork, AiNetwork>();
services.AddTransient<IRepo, Repository>();
services.AddTransient<IAiChatCategoryDataHelper, AiChatCategoryDataHelper>();
services.AddTransient<IAiCategoryManager, AiCategoryManager>();
services.AddTransient<IManageChatEntryClassificationService, ManageChatEntryClassificationService>();

var provider = services.BuildServiceProvider();
var chatClassificationService = provider.GetRequiredService<IManageChatEntryClassificationService>();
await chatClassificationService.ProcessCategories();


