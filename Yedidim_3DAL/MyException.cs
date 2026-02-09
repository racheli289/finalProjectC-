namespace Yedidim_3DAL
{
    public class MyException : Exception
    {
        public object Entity {  get;private set; }

        public MyException(String message,object entity) : base(message)
        { 
        Entity=entity;
        }
    }
}
