using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UiPath.CodedWorkflows;
using UiPath.CodedWorkflows.Interfaces;
using UiPath.Activities.Contracts;
using AIDemo2;

[assembly: WorkflowRunnerServiceAttribute(typeof(AIDemo2.WorkflowRunnerService))]
namespace AIDemo2
{
    public class WorkflowRunnerService
    {
        private readonly ICodedWorkflowServices _services;
        public WorkflowRunnerService(ICodedWorkflowServices services)
        {
            _services = services;
        }

        /// <summary>
        /// Invokes the CodedWorkflowExample.cs
        /// </summary>
		/// <param name="isolated">Indicates whether to isolate executions (run them within a different process)</param>
        public void CodedWorkflowExample(System.Boolean isolated)
        {
            var result = _services.WorkflowInvocationService.RunWorkflow(@"CodedWorkflowExample.cs", new Dictionary<string, object> { }, default, isolated, default, GetAssemblyName());
        }

        /// <summary>
        /// Invokes the CodedWorkflowExample.cs
        /// </summary>
        public void CodedWorkflowExample()
        {
            var result = _services.WorkflowInvocationService.RunWorkflow(@"CodedWorkflowExample.cs", new Dictionary<string, object> { }, default, default, default, GetAssemblyName());
        }

        /// <summary>
        /// Invokes the InvoiceValidationWorkflow.cs
        /// </summary>
		/// <param name="isolated">Indicates whether to isolate executions (run them within a different process)</param>
        public AIDemo2.ValidationResult InvoiceValidationWorkflow(AIDemo2.Invoice invoice, System.Boolean isolated)
        {
            var result = _services.WorkflowInvocationService.RunWorkflow(@"InvoiceValidationWorkflow.cs", new Dictionary<string, object> { { "invoice", invoice } }, default, isolated, default, GetAssemblyName());
            return (AIDemo2.ValidationResult)result["Output"];
        }

        /// <summary>
        /// Invokes the InvoiceValidationWorkflow.cs
        /// </summary>
        public AIDemo2.ValidationResult InvoiceValidationWorkflow(AIDemo2.Invoice invoice)
        {
            var result = _services.WorkflowInvocationService.RunWorkflow(@"InvoiceValidationWorkflow.cs", new Dictionary<string, object> { { "invoice", invoice } }, default, default, default, GetAssemblyName());
            return (AIDemo2.ValidationResult)result["Output"];
        }

        /// <summary>
        /// Invokes the Main.xaml
        /// </summary>
		/// <param name="isolated">Indicates whether to isolate executions (run them within a different process)</param>
        public void Main(System.Boolean isolated)
        {
            var result = _services.WorkflowInvocationService.RunWorkflow(@"Main.xaml", new Dictionary<string, object> { }, default, isolated, default, GetAssemblyName());
        }

        /// <summary>
        /// Invokes the Main.xaml
        /// </summary>
        public void Main()
        {
            var result = _services.WorkflowInvocationService.RunWorkflow(@"Main.xaml", new Dictionary<string, object> { }, default, default, default, GetAssemblyName());
        }

        private string GetAssemblyName()
        {
            var assemblyProvider = _services.Container.Resolve<ILibraryAssemblyProvider>();
            return assemblyProvider.GetLibraryAssemblyName(GetType().Assembly);
        }
    }
}