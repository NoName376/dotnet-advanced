using System.Runtime.CompilerServices;
using System.Text;

namespace Lowering.Primitive;

public class RecordsLowering
{
    public record Code1(int X, int Y);
    public class Lowering1 : IEquatable<Lowering1>
    {
        private readonly int _x;
        private readonly int _y;

        public int X
        {
            get => _x;
            init => _x = value;
        }

        public int Y
        {
            get => _y;
            init => _y = value;
        }

        public Lowering1(int X, int Y)
        {
            _x = X;
            _y = Y;
        }

        // used for with
        protected Lowering1(Lowering1 original)
        {
            _x = original._x;
            _y = original._y;
        }

        public virtual Lowering1 Clone() => new Lowering1(this);

        protected virtual Type EqualityContract => typeof(Lowering1);

        public virtual bool Equals(Lowering1? other) //By value
        {
            return (object)this == other ||
                   (other is not null &&
                    EqualityContract == other.EqualityContract &&
                    EqualityComparer<int>.Default.Equals(_x, other._x) &&
                    EqualityComparer<int>.Default.Equals(_y, other._y));
        }

        public override bool Equals(object? obj) => Equals(obj as Lowering1);

        public override int GetHashCode()
        {
            return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295
                    + EqualityComparer<int>.Default.GetHashCode(_x)) * -1521134295
                   + EqualityComparer<int>.Default.GetHashCode(_y);
        }

        public static bool operator ==(Lowering1? left, Lowering1? right)
            => (object?)left == right || (left?.Equals(right) ?? false);

        public static bool operator !=(Lowering1? left, Lowering1? right)
            => !(left == right);

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("Lowering1");
            sb.Append(" { ");
            if (PrintMembers(sb))
                sb.Append(' ');
            sb.Append('}');
            return sb.ToString();
        }

        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack(); // protection from infinity recursion
            builder.Append("X = ");
            builder.Append(X.ToString());
            builder.Append(", Y = ");
            builder.Append(Y.ToString());
            return true;
        }

        public void Deconstruct(out int X, out int Y)
        {
            X = this.X;
            Y = this.Y;
        }
    }


    public record struct Code2(string Name, int Age);
    public struct Lowering2 : IEquatable<Lowering2>
    {
        // mutable, NOT init
        public string Name { get; set; }
        public int Age { get; set; }

        public Lowering2(string Name, int Age)
        {
            this.Name = Name;
            this.Age = Age;
        }

        public bool Equals(Lowering2 other)
        {
            return EqualityComparer<string>.Default.Equals(Name, other.Name) &&
                   EqualityComparer<int>.Default.Equals(Age, other.Age);
        }

        public override bool Equals(object? obj)
            => obj is Lowering2 other && Equals(other);

        public override int GetHashCode()
        {
            return EqualityComparer<string>.Default.GetHashCode(Name) * -1521134295
                   + EqualityComparer<int>.Default.GetHashCode(Age);
        }

        public static bool operator ==(Lowering2 left, Lowering2 right) => left.Equals(right);
        public static bool operator !=(Lowering2 left, Lowering2 right) => !(left == right);

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("Lowering2");
            sb.Append(" { ");
            if (PrintMembers(sb))
                sb.Append(' ');
            sb.Append('}');
            return sb.ToString();
        }

        private bool PrintMembers(StringBuilder builder)   // private, not protected virtual
        {
            builder.Append("Name = ");
            builder.Append((object?)Name);
            builder.Append(", Age = ");
            builder.Append(Age.ToString());
            return true;
        }

        public void Deconstruct(out string Name, out int Age)
        {
            Name = this.Name;
            Age = this.Age;
        }
    }
    
    
    public readonly record struct Code3(string Name, int Age);
    public readonly struct Lowering3 : IEquatable<Lowering3>
    {
        // immutable, init prop
        public string Name { get; init; }
        public int Age { get; init; }

        public Lowering3(string Name, int Age)
        {
            this.Name = Name;
            this.Age = Age;
        }

        public bool Equals(Lowering3 other)
        {
            return EqualityComparer<string>.Default.Equals(Name, other.Name) &&
                   EqualityComparer<int>.Default.Equals(Age, other.Age);
        }

        public override bool Equals(object? obj)
            => obj is Lowering3 other && Equals(other);

        public override int GetHashCode()
        {
            return EqualityComparer<string>.Default.GetHashCode(Name) * -1521134295
                   + EqualityComparer<int>.Default.GetHashCode(Age);
        }

        public static bool operator ==(Lowering3 left, Lowering3 right) => left.Equals(right);
        public static bool operator !=(Lowering3 left, Lowering3 right) => !(left == right);

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("Lowering3");
            sb.Append(" { ");
            if (PrintMembers(sb))
                sb.Append(' ');
            sb.Append('}');
            return sb.ToString();
        }

        private bool PrintMembers(StringBuilder builder)
        {
            builder.Append("Name = ");
            builder.Append((object?)Name);
            builder.Append(", Age = ");
            builder.Append(Age.ToString());
            return true;
        }

        public void Deconstruct(out string Name, out int Age)
        {
            Name = this.Name;
            Age = this.Age;
        }
    }

    
    public record Code4(string Name) : IDisposable
    {
        public int Age { get; set; }
        private int _id;

        public int Birthday => 2026 - Age;
        public string Bio => $"Name: {Name}, Age: {Age}";
        
        public void Dispose()
        {
            Console.WriteLine("Disposing");
        }
    }

    public class Lowering4 : IDisposable, IEquatable<Lowering4>
    {
        private readonly string _name; // positional param → readonly, init
        private int _age; // body auto-property → NOT readonly, set
        private int _id; // user field, copied as is

        // positional param
        public string Name
        {
            get => _name;
            init => _name = value;
        }

        // body auto-property: mutable
        public int Age
        {
            get => _age;
            set => _age = value;
        }

        // computed: no field → NOT in Equals, but IN ToString
        public int Birthday => 2026 - Age;

        // computed: compiler lowers $"" into DefaultInterpolatedStringHandler
        public string Bio => $"Name: {Name}, Age: {Age}";

        public Lowering4(string Name)
        {
            _name = Name;
        }

        // used for with: copies ALL fields, including private _id
        protected Lowering4(Lowering4 original)
        {
            _name = original._name;
            _age = original._age;
            _id = original._id;
        }

        public virtual Lowering4 Clone() => new Lowering4(this);

        protected virtual Type EqualityContract => typeof(Lowering4);

        // user method: copied as is
        public void Dispose()
        {
            Console.WriteLine("Disposing");
        }

        public virtual bool Equals(Lowering4? other) // by value: ALL fields, including private
        {
            return (object)this == other ||
                   (other is not null &&
                    EqualityContract == other.EqualityContract &&
                    EqualityComparer<string>.Default.Equals(_name, other._name) &&
                    EqualityComparer<int>.Default.Equals(_age, other._age) &&
                    EqualityComparer<int>.Default.Equals(_id, other._id));
        }

        public override bool Equals(object? obj) => Equals(obj as Lowering4);

        public override int GetHashCode()
        {
            return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295
                     + EqualityComparer<string>.Default.GetHashCode(_name)) * -1521134295
                    + EqualityComparer<int>.Default.GetHashCode(_age)) * -1521134295
                   + EqualityComparer<int>.Default.GetHashCode(_id);
        }

        public static bool operator ==(Lowering4? left, Lowering4? right)
            => (object?)left == right || (left?.Equals(right) ?? false);

        public static bool operator !=(Lowering4? left, Lowering4? right)
            => !(left == right);

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("Lowering4");
            sb.Append(" { ");
            if (PrintMembers(sb))
                sb.Append(' ');
            sb.Append('}');
            return sb.ToString();
        }

        // only PUBLIC members: _id is skipped, computed Birthday/Bio are included
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("Name = ");
            builder.Append((object?)Name);
            builder.Append(", Age = ");
            builder.Append(Age.ToString());
            builder.Append(", Birthday = ");
            builder.Append(Birthday.ToString());
            builder.Append(", Bio = ");
            builder.Append((object?)Bio);
            return true;
        }

        // only positional params: Age is NOT here
        public void Deconstruct(out string Name)
        {
            Name = this.Name;
        }
    }
}