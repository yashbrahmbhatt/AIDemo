using System;
using System.Activities;
using UiPath.CodedWorkflows;
using UiPath.CodedWorkflows.Utils;
using System.Runtime;

namespace AIDemo2
{
    [System.ComponentModel.Browsable(false)]
    public class InvoiceValidationWorkflowActivity : System.Activities.Activity
    {
        public InArgument<AIDemo2.Invoice> invoice { get; set; }
        public OutArgument<AIDemo2.ValidationResult> Output { get; set; }

        public InvoiceValidationWorkflowActivity()
        {
            this.Implementation = () =>
            {
                return new InvoiceValidationWorkflowActivityChild()
                {
                    invoice = (this.invoice == null ? (InArgument<AIDemo2.Invoice>)Argument.CreateReference((Argument)new InArgument<AIDemo2.Invoice>(), "invoice") : (InArgument<AIDemo2.Invoice>)Argument.CreateReference((Argument)this.invoice, "invoice")),
                    Output = (this.Output == null ? (OutArgument<AIDemo2.ValidationResult>)Argument.CreateReference((Argument)new OutArgument<AIDemo2.ValidationResult>(), "Output") : (OutArgument<AIDemo2.ValidationResult>)Argument.CreateReference((Argument)this.Output, "Output")),
                };
            };
        }
    }

    internal class InvoiceValidationWorkflowActivityChild : UiPath.CodedWorkflows.AsyncTaskCodedWorkflowActivity
    {
        public InArgument<AIDemo2.Invoice> invoice { get; set; }
        public OutArgument<AIDemo2.ValidationResult> Output { get; set; }
        public System.Collections.Generic.IDictionary<string, object> newResult { get; set; }

        public InvoiceValidationWorkflowActivityChild()
        {
            DisplayName = "InvoiceValidationWorkflow";
        }

        protected override async System.Threading.Tasks.Task<Action<AsyncCodeActivityContext>> ExecuteAsync(AsyncCodeActivityContext context, System.Threading.CancellationToken cancellationToken)
        {
            var var_invoice = invoice.Get(context);
            var codedWorkflow = new global::AIDemo2.InvoiceValidationWorkflow();
            CodedWorkflowHelper.Initialize(codedWorkflow, new UiPath.CodedWorkflows.Utils.CodedWorkflowsFeatureChecker(new System.Collections.Generic.List<string>() { UiPath.CodedWorkflows.Utils.CodedWorkflowsFeatures.AsyncEntrypoints }), context);
            var result = await System.Threading.Tasks.Task.Run(() => CodedWorkflowHelper.RunWithExceptionHandlingAsync(() =>
            {
                if (codedWorkflow is IBeforeAfterRun codedWorkflowWithBeforeAfter)
                {
                    codedWorkflowWithBeforeAfter.Before(new BeforeRunContext() { RelativeFilePath = "InvoiceValidationWorkflow.cs" });
                }

                return System.Threading.Tasks.Task.CompletedTask;
            }, () =>
            {
                CodedExecutionHelper.Run(() =>
                {
                    {
                        var result = codedWorkflow.Execute(var_invoice);
                        newResult = new System.Collections.Generic.Dictionary<string, object>
                        {
                            {
                                "Output",
                                result
                            }
                        };
                    }
                }, cancellationToken);
                return System.Threading.Tasks.Task.FromResult(newResult);
            }, (exception, outArgs) =>
            {
                if (codedWorkflow is IBeforeAfterRun codedWorkflowWithBeforeAfter)
                {
                    codedWorkflowWithBeforeAfter.After(new AfterRunContext() { RelativeFilePath = "InvoiceValidationWorkflow.cs", Exception = exception });
                }

                return System.Threading.Tasks.Task.CompletedTask;
            }), cancellationToken);
            return endContext =>
            {
                Output.Set(endContext, (AIDemo2.ValidationResult)result["Output"]);
            };
        }
    }
}