using Microsoft.VisualStudio.TestTools.UnitTesting;
using NLog;
using Reqnroll;
using RestSharpReqnrollApi.IntegrationTests.Support;

namespace RestSharpReqnrollApi.IntegrationTests.Hooks;

[Binding]
public sealed class TestHooks
{
    private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
    private readonly ScenarioContext _scenarioContext;
    private readonly FeatureContext _featureContext;

    public TestHooks(ScenarioContext scenarioContext, FeatureContext featureContext)
    {
        _scenarioContext = scenarioContext;
        _featureContext = featureContext;
    }

    [BeforeTestRun]
    public static void BeforeTestRun(TestContext testContext)
    {
        LogManager.Setup().LoadConfigurationFromFile("nlog.config");

        if (testContext.Properties.Contains("BaseUrl"))
            EnvironmentConfig.BaseUrl = testContext.Properties["BaseUrl"]!.ToString()!;

        if (testContext.Properties.Contains("Environment"))
            EnvironmentConfig.Environment = testContext.Properties["Environment"]!.ToString()!;

        Logger.Info("==================== Test Run Started ====================");
        Logger.Info($"  Environment: {EnvironmentConfig.Environment}");
        Logger.Info($"  Base URL:    {EnvironmentConfig.BaseUrl}");
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        Logger.Info("==================== Test Run Finished ====================");
        LogManager.Shutdown();
    }

    [BeforeFeature]
    public static void BeforeFeature(FeatureContext featureContext)
    {
        Logger.Info($"---------- Feature Started: {featureContext.FeatureInfo.Title} ----------");
    }

    [AfterFeature]
    public static void AfterFeature(FeatureContext featureContext)
    {
        Logger.Info($"---------- Feature Finished: {featureContext.FeatureInfo.Title} ----------");
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        Logger.Info($"  Scenario Started: {_scenarioContext.ScenarioInfo.Title}");
    }

    [AfterScenario]
    public void AfterScenario()
    {
        var status = _scenarioContext.TestError == null ? "PASSED" : "FAILED";
        Logger.Info($"  Scenario Finished: {_scenarioContext.ScenarioInfo.Title} [{status}]");

        if (_scenarioContext.TestError != null)
        {
            Logger.Error($"  Error: {_scenarioContext.TestError.Message}");
        }
    }

    [BeforeStep]
    public void BeforeStep()
    {
        Logger.Info($"    Step: {_scenarioContext.StepContext.StepInfo.StepDefinitionType} {_scenarioContext.StepContext.StepInfo.Text}");
    }

    [AfterStep]
    public void AfterStep()
    {
        if (_scenarioContext.TestError != null)
        {
            Logger.Error($"    Step Failed: {_scenarioContext.StepContext.StepInfo.Text}");
        }
    }
}
