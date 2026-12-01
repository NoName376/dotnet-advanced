using System.Runtime.CompilerServices;

namespace Lowering.Primitive;

public class StringInterpolationLowering
{
    public string Code1(string name, string city)
    {
        return $"Hi, {name} from {city}!";
    }
    public string Lowering1(string name, string city)
    {
        return string.Concat("Hi, ", name, " from ", city, "!");
    }
    
    public string Code2(int x, double y)
    {
        return $"x={x}, y={y}";
    }
    public string Lowering2(int x, double y)
    {
        var h = new DefaultInterpolatedStringHandler(literalLength: 6, formattedCount: 2);
        h.AppendLiteral("x=");
        h.AppendFormatted(x);
        h.AppendLiteral(", y=");
        h.AppendFormatted(y);
        return h.ToStringAndClear();
    }
    
    public string Code3(double price, string name)
    {
        return $"[{price:F2}|{name,-10}]";
    }

    public string Lowering3(double price, string name)
    {
        var h = new DefaultInterpolatedStringHandler(literalLength: 3, formattedCount: 2);
        h.AppendLiteral("[");
        h.AppendFormatted(price, "F2");
        h.AppendLiteral("|");
        h.AppendFormatted(name, -10);
        h.AppendLiteral("]");
        return h.ToStringAndClear();
    }
    
    public bool Code4(Span<char> destination, int x, out int written)
    {
        return destination.TryWrite($"x={x}", out written);
    }

    public bool Lowering4(Span<char> destination, int x, out int written)
    {
        var h = new MemoryExtensions.TryWriteInterpolatedStringHandler(
            literalLength: 2, formattedCount: 1, destination, out bool shouldAppend);

        if (shouldAppend && h.AppendLiteral("x=") && h.AppendFormatted(x))
        { }

        return MemoryExtensions.TryWrite(destination, ref h, out written);
    }
    
    public record Order(int Id, decimal Price, int Quantity);

    private static decimal ComputeTotal(Order order)
    {
        Console.WriteLine("ComputeTotal called");
        return order.Price * order.Quantity;
    }

    public void Code5(Logger log, Order order)
    {
        log.Log(LogLevel.Debug, $"order {order.Id}: total={ComputeTotal(order)}");
    }
    public void Lowering5(Logger log, Order order)
    {
        var handler = new LogHandler(14, 2, log, LogLevel.Debug, out bool shouldAppend);

        if (shouldAppend)
        {
            handler.AppendLiteral("order ");
            handler.AppendFormatted(order.Id);
            handler.AppendLiteral(": total=");
            handler.AppendFormatted(ComputeTotal(order));
        }

        log.Log(LogLevel.Debug, ref handler);
    }
    
    private int _counter;

    public void Code6(Logger log)
    {
        log.Log(LogLevel.Debug, $"next id = {_counter++}");
    }

    public void Lowering6(Logger log)
    {
        var handler = new LogHandler(10, 1, log, LogLevel.Debug, out bool shouldAppend);

        if (shouldAppend)
        {
            handler.AppendLiteral("next id = ");
            handler.AppendFormatted(_counter++);
        }

        log.Log(LogLevel.Debug, ref handler);
    }
    
    [InterpolatedStringHandler]
    public ref struct LogHandler
    {
        private DefaultInterpolatedStringHandler _inner;

        public LogHandler(int literalLength, int formattedCount,
            Logger logger, LogLevel level, out bool shouldAppend)
        {
            shouldAppend = logger.IsEnabled(level);
            _inner = shouldAppend
                ? new DefaultInterpolatedStringHandler(literalLength, formattedCount)
                : default;
        }

        public void AppendLiteral(string s) => _inner.AppendLiteral(s);
        public void AppendFormatted<T>(T value) => _inner.AppendFormatted(value);
        public void AppendFormatted<T>(T value, string? format) => _inner.AppendFormatted(value, format);

        internal string ToStringAndClear() => _inner.ToStringAndClear();
    }
    public enum LogLevel { Debug, Info, Warn, Error }

    public sealed class Logger
    {
        public LogLevel MinLevel { get; set; } = LogLevel.Info;

        public bool IsEnabled(LogLevel level) => level >= MinLevel;

        public void Log(LogLevel level,
            [InterpolatedStringHandlerArgument("", "level")] ref LogHandler message)
        {
            if (!IsEnabled(level)) return;
            Write(level, message.ToStringAndClear());
        }

        private static void Write(LogLevel level, string text) =>
            Console.WriteLine($"[{level}] {text}");
    }
}
