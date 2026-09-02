using FluentValidation;
using LocalAiLibrary.AiLibrary;
using LocalAiLibrary.AiLibrary.AiDbService;
using LocalAiLibrary.AiLibrary.AiSessionService;
using LocalAiLibrary.AiLibrary.CategoryClassification;
using LocalAiLibrary.AiLibrary.CategoryClassification.AiCategoryDbService;
using LocalAiLibrary.AiLibrary.CategoryClassification.AiCategoryService;
using LocalAiLibrary.AiLibrary.CategoryClassification.Models;
using LocalAiLibrary.AiLibrary.ChatService;
using LocalAiLibrary.AiLibrary.ChatService.Models;
using LocalAiLibrary.AiLibrary.Network;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Utilities.Email;
using Utilities.Network;
using Utilities.Repo;

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory()) 
    .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true) 
    .Build();

var services = new ServiceCollection();

services.AddHttpContextAccessor();
services.AddDistributedMemoryCache();
services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

services.Configure<AiConfig>(config.GetSection("AI-Config"));
services.Configure<AiChatCategoryConfig>(config.GetSection("AI-ChatCategory"));

services.AddValidatorsFromAssembly(typeof(AiManager).Assembly);

services.AddTransient<IAiCommunicationManager, AiCommunicationManager>();
services.AddTransient<IAiManager, AiManager>();
services.AddTransient<IChatSessionService, ChatSessionService>();

services.AddTransient<INetwork, Network>();
services.AddTransient<IAiNetwork, AiNetwork>();
services.AddTransient<IRepo, Repository>();
services.AddTransient<IAiChatCategoryRepo, AiChatCategoryRepo>();
services.AddTransient<IAiCategoryManager, AiCategoryManager>();
services.AddTransient<IManageChatEntryClassificationService, ManageChatEntryClassificationService>();
services.AddTransient<IAiRepo, AiRepo>();
services.AddTransient<IEmail, Email>();

var provider = services.BuildServiceProvider();
var chatClassificationService = provider.GetRequiredService<IAiManager>();
await chatClassificationService.ProcessCategories();


