namespace IoTSensor.Domain.Exceptions;

public abstract class DomainException(string message) : Exception(message);

public sealed class NotFoundException(string message) : DomainException(message);

public sealed class BadRequestException(string message) : DomainException(message);

public sealed class ConflictException(string message) : DomainException(message);
