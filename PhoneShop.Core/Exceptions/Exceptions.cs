namespace PhoneShop.Core.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"'{name}' với id = '{key}' không tìm thấy.") { }
}

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}

public class OutOfStockException : Exception
{
    public OutOfStockException(string productName)
        : base($"Sản phẩm '{productName}' không đủ tồn kho.") { }
}
