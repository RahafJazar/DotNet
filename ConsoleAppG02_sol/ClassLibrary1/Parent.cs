namespace ClassLibrary1
{
    public class Parent
    {
        internal int InternalProp{ get; set; }
        public int PublicProp{ get; set; }
        private int PrivateProp{ get; set; }
        protected int ProtectedProp{ get; set; }
        private protected int  PrivateProtectedProp{ get; set; }
       protected internal int ProtectedInternalProp{ get; set; }
    }
}
