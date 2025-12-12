namespace responsi_dua
{
    public class Developer
    {
        private string _idDev;
        private string _nama;
        private string _status; 
        private int _fitur;
        private int _bug;
        private string _idProj;

        public string IdDev
        {
            get { return _idDev; }
            set { _idDev = value; }
        }

        public string Nama
        {
            get { return _nama; }
            set { _nama = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public int Fitur
        {
            get { return _fitur; }
            set { _fitur = value; }
        }

        public int Bug
        {
            get { return _bug; }
            set { _bug = value; }
        }

        public string IdProj
        {
            get { return _idProj; }
            set { _idProj = value; }
        }
    }
}
