public enum CarType {
    Tesla,
    BMW,
    Lada,
    Kia,
    Audi
}

public interface ICar {
    string GetDescription();
}

public interface IElectric { }
public interface IGas { }

public interface IManualGearbox { }
public interface IAutomaticGearbox { }

public abstract class ACar : ICar {
    public string Brand { get; set; } = "";
    public string Country { get; set; } = "";
    public int Seats { get; set; } = 5;

    public virtual string GetDescription() {
        return Brand + " (" + Country + "): ";
    }
}

public abstract class AElectricCar : ACar, IElectric {
    public override string GetDescription() {
        return base.GetDescription() + "электрокар с ";
    }
}

public abstract class AGasCar : ACar, IGas {
    public override string GetDescription() {
        return base.GetDescription() + "бензиновый автомобиль с ";
    }
}

public abstract class AAutomaticElectricCar : AElectricCar, IAutomaticGearbox {
    public override string GetDescription() {
        return base.GetDescription() + "автоматической коробкой передач, ";
    }
}

public abstract class AManualGasCar : AGasCar, IManualGearbox {
    public override string GetDescription() {
        return base.GetDescription() + "механической коробкой передач, ";
    }
}

public abstract class AAutomaticGasCar : AGasCar, IAutomaticGearbox {
    public override string GetDescription() {
        return base.GetDescription() + "автоматической коробкой передач, ";
    }
}

// Конкретные машины

public class Tesla : AAutomaticElectricCar {
    public Tesla() {
        Brand = "Tesla";
        Country = "США";
        Seats = 5;
    }

    public override string GetDescription() {
        return base.GetDescription() + Seats + " местами, автопилотом на борту";
    }
}

public class BMW : AAutomaticGasCar {
    public BMW() {
        Brand = "BMW";
        Country = "Германия";
        Seats = 5;
    }

    public override string GetDescription() {
        return base.GetDescription() + Seats + " местами, спортивным режимом";
    }
}

public class Lada : AManualGasCar {
    public Lada() {
        Brand = "Lada";
        Country = "Россия";
        Seats = 5;
    }

    public override string GetDescription() {
        return base.GetDescription() + Seats + " местами, без кондиционера";
    }
}

public class Kia : AAutomaticGasCar {
    public Kia() {
        Brand = "Kia";
        Country = "Южная Корея";
        Seats = 5;
    }

    public override string GetDescription() {
        return base.GetDescription() + Seats + " местами, навигацией";
    }
}

public class Audi : AAutomaticGasCar {
    public Audi() {
        Brand = "Audi";
        Country = "Германия";
        Seats = 4;
    }

    public override string GetDescription() {
        return base.GetDescription() + Seats + " местами, полным приводом";
    }
}

// Фабрика

public static class CarFactory {
    public static ICar CreateCar(CarType type) {
        switch (type) {
            case CarType.Tesla: return new Tesla();
            case CarType.BMW: return new BMW();
            case CarType.Lada: return new Lada();
            case CarType.Kia: return new Kia();
            case CarType.Audi: return new Audi();
            default: throw new Exception("Неизвестная марка");
        }
    }
}
