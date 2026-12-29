namespace ConsoleApp2
{
    class Developer : Employee
    {
        // public string ProgrammingLanguage{get;set;}="";

        // public void WriteCode()
        // {
        //     Console.WriteLine(
        //         $"{Name} is writing {ProgrammingLanguage} code."
        //     );
        // }
        public Developer(string name) : base(name)
        {
            
        }
        
    }
}