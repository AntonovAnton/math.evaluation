namespace MathEvaluation;

public partial class MathExpression
{
    /// <inheritdoc cref="Evaluate(MathParameters?)" />
    [RequiresUnreferencedCode("Binding object as parameters requires reflection which may access trimmed members")]
    public Complex EvaluateComplex(object parameters)
        => Evaluate<Complex>(parameters);

    /// <inheritdoc cref="Evaluate(MathParameters?)" />
    public Complex EvaluateComplex(IDictionary<string, Complex> parameters)
        => Evaluate(parameters);

    /// <inheritdoc cref="Evaluate(MathParameters?)" />
    public Complex EvaluateComplex(IDictionary<string, object> parameters)
        => Evaluate<Complex>(parameters);

    /// <inheritdoc cref="Evaluate(MathParameters?)" />
    public Complex EvaluateComplex(MathParameters? parameters = null)
        => Evaluate<Complex>(parameters);
}