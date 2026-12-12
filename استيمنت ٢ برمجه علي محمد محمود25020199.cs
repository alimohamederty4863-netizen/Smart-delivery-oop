using System;

// كلاس العنوان: بيشيل المدينة والشارع ورقم العمارة
class DeliveryAddress
{
    public string City, Street;
    public int BuildingNumber;

    public DeliveryAddress(string c, string s, int b) { City = c; Street = s; BuildingNumber = b; }

    // بترجّع العنوان كامل في نص واحد
    public string GetFullAddress() => BuildingNumber + " " + Street + ", " + City;
}

// الكلاس الأساسي لكل أنواع الشحنات
class Shipment
{
    public string TrackingCode { get; }                    // كود التتبع: بيتحدد مرة واحدة في الـ constructor وبس
    public string Description { get; set; }                // وصف الشحنة
    public decimal Weight { get; set; }                    // الوزن
    public decimal DeliveryFee { get; private set; }       // رسوم التوصيل: بتتغير من جوه الكلاس بس
    public string Destination { get; set; }                // الوجهة
    public DeliveryAddress DeliveryAddress { get; set; }   // عنوان التسليم

    // الـ constructor: بيتأكد من الشروط وبعدين بيحط القيم
    public Shipment(string code, string desc, decimal w, decimal fee, string dest, DeliveryAddress addr)
    {
        if (string.IsNullOrWhiteSpace(desc) || string.IsNullOrWhiteSpace(dest)) throw new Exception("Empty text");  // الوصف والوجهة مينفعش يبقوا فاضيين
        if (w <= 0 || fee <= 0) throw new Exception("Weight and fee must be > 0");                                  // الوزن والرسوم لازم أكبر من صفر
        TrackingCode = code; Description = desc; Weight = w; DeliveryFee = fee; Destination = dest; DeliveryAddress = addr;
    }

    // التكلفة المتوقعة: الرسوم + الوزن × 5 (virtual عشان الأنواع التانية تعدّلها)
    public virtual decimal EstimatedCost => DeliveryFee + Weight * 5;

    // تعديل الرسوم: بس لو الرقم الجديد أكبر من صفر
    public void UpdateDeliveryFee(decimal n) { if (n > 0) DeliveryFee = n; }

    // طباعة الشحنة (virtual عشان الأنواع التانية تطبع بطريقتها)
    public virtual void PrintShipment()
    {
        Console.WriteLine("Standard Shipment\n");
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Weight        : " + Weight + " KG");
        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}

// الشحنة العادية: بترث كل حاجة من Shipment من غير إضافات
class StandardShipment : Shipment
{
    public StandardShipment(string c, string d, decimal w, decimal f, string dst, DeliveryAddress a) : base(c, d, w, f, dst, a) { }
}

// الشحنة السريعة: فيها رسوم إضافية
class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; }   // الرسوم الإضافية

    public ExpressShipment(string c, string d, decimal w, decimal f, string dst, DeliveryAddress a, decimal extra) : base(c, d, w, f, dst, a)
    {
        if (extra < 0) throw new Exception("ExtraFee must be >= 0");   // لازم تكون صفر أو أكتر
        ExtraFee = extra;
    }

    // التكلفة = تكلفة الأساس + الرسوم الإضافية
    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment\n");
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Weight        : " + Weight + " KG");
        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}

// الشحنة الدولية: فيها دولة الوجهة ورسوم الجمارك
class InternationalShipment : Shipment
{
    public string DestinationCountry { get; }   // الدولة
    public decimal CustomsFee { get; }          // رسوم الجمارك

    public InternationalShipment(string c, string d, decimal w, decimal f, string dst, DeliveryAddress a, string country, decimal customs) : base(c, d, w, f, dst, a)
    {
        if (string.IsNullOrWhiteSpace(country) || customs < 0) throw new Exception("Invalid country or customs fee");  // الدولة مش فاضية والجمارك >= 0
        DestinationCountry = country; CustomsFee = customs;
    }

    // التكلفة = تكلفة الأساس + رسوم الجمارك
    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment\n");
        Console.WriteLine("Tracking Code       : " + TrackingCode);
        Console.WriteLine("Description         : " + Description);
        Console.WriteLine("Weight              : " + Weight + " KG");
        Console.WriteLine("Delivery Fee        : " + DeliveryFee + " EGP");
        Console.WriteLine("Destination Country : " + DestinationCountry);
        Console.WriteLine("Customs Fee         : " + CustomsFee + " EGP");
        Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
    }
}

// مركز التوصيل: بيخزن لحد 20 شحنة
class DeliveryCenter
{
    Shipment[] list = new Shipment[20];   // المصفوفة private ومحدش يوصلها من بره
    public string CenterName { get; set; }

    public DeliveryCenter(string name) { CenterName = name; }

    // الـ indexer: بيجيب أو بيحط شحنة بالرقم. لو الرقم غلط بيرجّع null ومش بيعمل حاجة
    public Shipment this[int i]
    {
        get { return (i >= 0 && i < 20) ? list[i] : null; }
        set { if (i >= 0 && i < 20) list[i] = value; }
    }

    // إضافة شحنة في أول مكان فاضي. لو المركز اتملى بترجّع false
    public bool AddShipment(Shipment s)
    {
        for (int i = 0; i < 20; i++)
            if (list[i] == null) { list[i] = s; Console.WriteLine("Shipment Added Successfully."); return true; }
        return false;
    }

    // بحث بكود التتبع: بترجّع الشحنة أو null لو مش موجودة
    public Shipment SearchShipment(string code)
    {
        foreach (var s in list) if (s != null && s.TrackingCode == code) return s;
        return null;
    }

    // مسح شحنة بكود التتبع: true لو اتمسحت، false لو مش موجودة
    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < 20; i++)
            if (list[i] != null && list[i].TrackingCode == code) { list[i] = null; return true; }
        return false;
    }

    // طباعة كل الشحنات
    public void PrintAllShipments()
    {
        Console.WriteLine("\n==========================================");
        Console.WriteLine("Delivery Center : " + CenterName);
        Console.WriteLine("==========================================");
        foreach (var s in list) if (s != null) { s.PrintShipment(); Console.WriteLine("\n------------------------------------------\n"); }
    }
}

class Program
{
    // دوال مساعدة لقراية النص والرقم والعنوان من المستخدم
    static string Ask(string m) { Console.Write(m + ": "); return Console.ReadLine(); }
    static decimal Num(string m) { return decimal.Parse(Ask(m)); }
    // عنوان جاهز بدل ما نسأل عنه كل مرة (عشان نقلل الإدخال وقت التجربة)
    static DeliveryAddress Addr() { return new DeliveryAddress("Cairo", "Main St", 1); }

    static void Main()
    {
        // 1 و2: إنشاء المركز وقراية اسمه
        var center = new DeliveryCenter(Ask("Enter Delivery Center Name"));

        // 3 و4 و5 و6: إنشاء الشحنات التلاتة وقراية بياناتها
        Console.WriteLine("\n-- Standard --");
        var s1 = new StandardShipment(Ask("Code"), Ask("Description"), Num("Weight"), Num("Fee"), Ask("Destination"), Addr());
        Console.WriteLine("\n-- Express --");
        var s2 = new ExpressShipment(Ask("Code"), Ask("Description"), Num("Weight"), Num("Fee"), Ask("Destination"), Addr(), Num("Extra Fee"));
        Console.WriteLine("\n-- International --");
        var s3 = new InternationalShipment(Ask("Code"), Ask("Description"), Num("Weight"), Num("Fee"), Ask("Destination"), Addr(), Ask("Country"), Num("Customs Fee"));

        // 7: إضافة الشحنات للمركز
        Console.WriteLine();
        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        // 8: طباعة كل الشحنات
        center.PrintAllShipments();

        // 9: بحث بكود موجود
        var found = center.SearchShipment(Ask("Code to search"));
        if (found != null) { Console.WriteLine(); found.PrintShipment(); } else Console.WriteLine("Shipment not found.");

        // 10: مسح شحنة بكودها
        Console.WriteLine(center.RemoveShipment(Ask("\nCode to remove")) ? "Shipment removed." : "Shipment not found.");

        // 11: طباعة الشحنات المتبقية
        center.PrintAllShipments();
    }
}
