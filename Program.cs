using System.Security.Cryptography.X509Certificates;

namespace lab_project_1
{
    public class Tenant
    {
        public int Id { get; set; }
        public string Name{ get; set; }

       
    }

    public class Plan
    {
        public int Id { get; set; }
        public string Name{ get; set; }
        public decimal Price { get; set; }

      
    }
    public class Subscription
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }

        public int PlanId { get; set; }
        

        public int DateTime { get; set; }
        

       
        
    }
    public class Invoice
    {
        public int Id { get; set; }
        public int SubscriptionId { get; set; }
        

        public int Amount { get; set; }
        public int DiscountApply{ get; set; }
        public int  DateTime  { get; set; }

        
    }
    public class Payment
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int Invoice { get; set; }

        public int Amount { get; set; }
        
    }
}
}
