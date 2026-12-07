namespace Inkfy.Domain.Exceptions;

public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string message) : base(message) { }
}

public class RecursoNaoEncontradoException : Exception
{
    public RecursoNaoEncontradoException(string message) : base(message) { }
}

public class ConflitoException : Exception
{
    public ConflitoException(string message) : base(message) { }
}

public class NaoAutorizadoException : Exception
{
    public NaoAutorizadoException(string message) : base(message) { }
}
