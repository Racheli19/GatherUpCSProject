using GatherUp.core.DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace GatherUp.Infrastructure.XML
{
    public class ReceiptXmlRepository : XmlRepository<ReceiptDetails>
    {
        private readonly string _receiptsFolder;

        public ReceiptXmlRepository(string basePath) : base(basePath)
        {
            _receiptsFolder = Path.Combine(basePath, "Receipts");
            Directory.CreateDirectory(_receiptsFolder);
        }


        public override void Add(ReceiptDetails entity)
        {
           
            XDocument doc = XDocument.Load(xmlfilePath);

            if (doc.Root.Elements("Receipt").Any(x => (int)x.Attribute("Id") == entity.Id))
                throw new InvalidOperationException("Receipt with this Id already exists");


            XElement newReceipt = new XElement("Receipt",
                new XAttribute("Id", entity.Id),
                new XElement("ReceiptNumber", entity.ReceiptNumber),
                new XElement("Amount", entity.Amount),
                new XElement("Date", entity.Date),
                new XElement("FilePath", entity.FilePath)
            );

            string newFileName = $"receipt_{entity.Id}.pdf";
            string destinationPath = Path.Combine(_receiptsFolder, newFileName);
            if (!File.Exists(destinationPath))
                File.Copy(entity.FilePath, destinationPath);

            newReceipt.Element("FilePath").Value = destinationPath;

            doc.Root.Add(newReceipt);
            doc.Save(xmlfilePath);
        }

        public override ReceiptDetails GetById(int id)
        {
            XDocument doc = XDocument.Load(xmlfilePath);
            XElement element = doc.Root.Elements("Receipt").FirstOrDefault(x => (int)x.Attribute("Id") == id);
            if (element == null) throw new KeyNotFoundException($"ReceiptDetails with Id={id} was not found.");
            return new ReceiptDetails
            {
                Id = (int)element.Attribute("Id"),
                ReceiptNumber = (string)element.Element("ReceiptNumber"),
                Amount = (decimal)element.Element("Amount"),
                Date = (DateTime)element.Element("Date"),
                FilePath = (string)element.Element("FilePath")
            };
        }
        public override IEnumerable<ReceiptDetails> GetAll()
        {
            XDocument doc = XDocument.Load(xmlfilePath);
            return doc.Root.Elements("Receipt")
                .Select(x => new ReceiptDetails
                {
                    Id = (int)x.Attribute("Id"),
                    ReceiptNumber = (string)x.Element("ReceiptNumber"),
                    Amount = (decimal)x.Element("Amount"),
                    Date = (DateTime)x.Element("Date"),
                    FilePath = (string)x.Element("FilePath")
                });
        }
        public override void Update(ReceiptDetails entity) =>
            throw new NotSupportedException("Cannot update a receipt after creation");

        public override void Delete(int id) =>
            throw new NotSupportedException("Cannot delete a receipt after creation");




    }



}
