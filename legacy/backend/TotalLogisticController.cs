using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using api.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic.FileIO;
using Newtonsoft.Json;

namespace api.Controllers.TotalLogistic
{
    [Authorize(Roles = "Admin, TotalLogistic")]
    [Route("api/total-logistic")]
    [ApiController]
    public class TotalLogisticController : Controller
    {
        [HttpPost]
        [Route("convert-csv")]
        public async Task<IActionResult> ConvertCsv(IFormFile file)
        {
            var csv = await ReadFormFileAsync(file);

            var parser = new TextFieldParser(new StringReader(csv));
            parser.SetDelimiters(";");

            var cabeceraInput = parser.ReadFields();

            var totalLogisticInputList = new List<TotalLogisticInput>();
            var cont = true;
            while (cont)
            {
                var line = parser.ReadLine();
                if (line != null)
                {
                    var lineaSplit = line.Split(";");
                    totalLogisticInputList.Add(new TotalLogisticInput
                    (
                        lineaSplit[0],
                        lineaSplit[1],
                        lineaSplit[2],
                        lineaSplit[3],
                        lineaSplit[4],
                        lineaSplit[5],
                        lineaSplit[6],
                        lineaSplit[7],
                        lineaSplit[8],
                        lineaSplit[9],
                        lineaSplit[10]
                    ));
                }
                else
                {
                    cont = false;
                }
            }



            //por cada línea vamos a agrupar las partidas
            var partidasgInputList = new List<TotalLogisticInput>();

            foreach (var input in totalLogisticInputList)
            {
                input.TaricNumber = TaricNumberValidation(input.TaricNumber);

                if(input.Price > 0){

                    var found = 0;
                    foreach (var agrupado in partidasgInputList) {
                        if(input.capituloTaric == agrupado.capituloTaric){
                            
                            if(input.Price > agrupado.PriceMayorValor){
                                agrupado.PriceMayorValor = input.Price;
                                agrupado.TaricMayorValor = input.TaricNumber;
                            }
                            
                            agrupado.NetWeight = agrupado.NetWeight + input.NetWeight;
                            agrupado.GrossWeight = agrupado.GrossWeight + input.GrossWeight;
                            agrupado.Price = agrupado.Price + input.Price;
                            found = 1;

                            
                            break;
                        }
                    }

                    if (found == 0){
                            partidasgInputList.Add(input);
                            Console.WriteLine("- Añado: " + input.capituloTaric+ " - " + input.TaricNumber);

                    }
                }
            }

            //Comprobamos los pesos
            foreach(var input in partidasgInputList){

                input.NetWeight = decimal.ToInt32(input.NetWeight);

                if(input.NetWeight > input.GrossWeight){
                    input.GrossWeight =  decimal.ToInt32(input.NetWeight);
                }else if (input.NetWeight == 0){
                    input.NetWeight = input.GrossWeight;
                }
                
            }

            partidasgInputList = partidasgInputList.OrderBy(x => x.TaricNumber).ToList();


            var builder = new StringBuilder();

            Int32 totalGrossWeight = partidasgInputList.Sum(tl => tl.GrossWeight);
            Int32 totalNetWeight = Decimal.ToInt32(partidasgInputList.Sum(tl => decimal.ToInt32(tl.NetWeight)));

            var totalPrice = partidasgInputList.Sum(tl => tl.Price);
            var todayDateFormatted = DateTime.Today.Day +"/"+DateTime.Today.Month + "/"+DateTime.Today.Year;
            var cul = new CultureInfo("es-ES");
            string matricula = partidasgInputList.First().Traid;

            var cabecera = 
                $"1;E;EX;A Normal;;2911;ALDI DOS HERMANAS SUPERMERCADOS, S.L;B91405142;POLIGONO INDUSTRIAL DE LA ISLA, C/ TORRE DE LOS HERBEROS, S/N;41703;DOS HERMANAS;ES;ALDI DOS HERMANAS SUPERMERCADOS, S.L.;B91405142;AVENIDA GENERAL POLAVIEJA, 5$;52006;MELILLA;ES;ES;MELILLA;;0;EXW;SEVILLA;RUSADIR;CY;EUROS;99;1 Maritimo;ES002911;ES002911;503300;;{totalGrossWeight};{totalNetWeight};{matricula};B91405142;{totalPrice};;;;;;;;;;;;;;;;;;;;;;;;;;ES;;;11";


            // cabecera
            builder.AppendLine(cabecera);

            foreach (var input in partidasgInputList)
            {
                if(input.Price > 0){
                    // builder.AppendLine($"0;{input.GrossWeight};{decimal.ToInt32(input.NetWeight)}; {input.Description};;;{input.TaricMayorValor};{input.Price.ToString(cul)};;ES;29;;;10.00;;;;1003;;{todayDateFormatted};N705;ES00;{todayDateFormatted};1833;;{todayDateFormatted};;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;");
                    builder.AppendLine($"0;0;{decimal.ToInt32(input.NetWeight)}; {input.Description};;;{input.TaricMayorValor};{input.Price.ToString(cul)};;ES;29;;;10.00;;;;1003;;{todayDateFormatted};1833;;{todayDateFormatted};;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;");

                }

            }


            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", "expedientes");
        }

        [HttpPost]
        [Route("convert-csv-ipsi")]
        public async Task<IActionResult> ConvertCsvIpsi(IFormFile file)
        {
            var csv = await ReadFormFileAsync(file);

            var parser = new TextFieldParser(new StringReader(csv));
            parser.SetDelimiters(";");

            var cabeceraInput = parser.ReadFields();

            var totalLogisticInputList = new List<TotalLogisticInput>();
            var cont = true;
            while (cont)
            {
                var line = parser.ReadLine();
                if (line != null)
                {
                    var lineaSplit = line.Split(";");
                    totalLogisticInputList.Add(new TotalLogisticInput
                    (
                        lineaSplit[0],
                        lineaSplit[1],
                        lineaSplit[2],
                        lineaSplit[3],
                        lineaSplit[4],
                        lineaSplit[5],
                        lineaSplit[6],
                        lineaSplit[7],
                        lineaSplit[8],
                        lineaSplit[9],
                        lineaSplit[10]
                    ));
                }
                else
                {
                    cont = false;
                }
            }

            //por cada línea vamos a agrupar las partidas
            var partidasgInputList = new List<TotalLogisticInput>();
            var cul = new CultureInfo("es-ES");

            foreach (var input in totalLogisticInputList)
            {
                
                input.TaricNumber = TaricNumberValidation(input.TaricNumber);

                if(input.Price > 0){

                    var found = 0;
                    foreach (var agrupado in partidasgInputList) {
                        if(input.capituloTaric == agrupado.capituloTaric){
                            agrupado.NetWeight = agrupado.NetWeight +input.NetWeight;
                            agrupado.GrossWeight = agrupado.GrossWeight + input.GrossWeight;
                            agrupado.Price = agrupado.Price + input.Price;
                            found = 1;

                            break;
                        }
                    }

                    if (found == 0){
                            partidasgInputList.Add(input);
                    }
                }
            }


            var builder = new StringBuilder();

            var cabecera =
                "Codigo;Descripcion;Porcentaje;Importe;IPSI";


            // cabecera
            builder.AppendLine(cabecera);

   

            var porcentaje = "";

            partidasgInputList = partidasgInputList.OrderBy(x => x.TaricNumber).ToList();


            //valores ipsi
             string[] partidasIpsi = {"01010000","01020000","01030000","01040000","01050000","01060000","02010000","02020000","02030000","02040000","02050000","02060000","02070000","02080000","02090000","02100000","03010000","03020000","03030000","03040000","03050000","03060000","03070000","03080000","04010000","04020000","04030000","04040000","04050000","04060000","04070000","04080000","04090000","04100000","05010000","05020000","05040000","05050000","05060000","05070000","05080000","05100000","05110000","06010000","06020000","06030000","06040000","07010000","07020000","07030000","07040000","07050000","07060000","07070000","07080000","07090000","07100000","07110000","07120000","07130000","07140000","08010000","08020000","08030000","08040000","08050000","08060000","08070000","08080000","08090000","08100000","08110000","08120000","08130000","08140000","09010000","09020000","09030000","09040000","09050000","09060000","09070000","09080000","09090000","09100000","10010000","10020000","10030000","10040000","10050000","10060000","10070000","10080000","11010000","11020000","11030000","11040000","11050000","11060000","11070000","11080000","11090000","12010000","12020000","12030000","12040000","12050000","12060000","12070000","12080000","12090000","12100000","12110000","12120000","12130000","12140000","13010000","13020000","14010000","14040000","15010000","15020000","15030000","15040000","15050000","15060000","15070000","15080000","15090000","15100000","15110000","15120000","15130000","15140000","15150000","15160000","15170000","15180000","15200000","15210000","16010000","16020000","16030000","16040000","16050000","17010000","17020000","17030000","17040000","18010000","18020000","18030000","18040000","18050000","18060000","19010000","19020000","19030000","19040000","19050000","19053100","19053200","19059045","20010000","20020000","20030000","20040000","20050000","20060000","20070000","20080000","20090000","21010000","21020000","21030000","21040000","21050000","21060000","21061020","21061080","22010000","22020000","22029900","22030000","22030010","22040000","22042900","22050000","22060000","22070000","22080000","22090000","23010000","23020000","23030000","23040000","23050000","23060000","23070000","23080000","23090000","24010000","24020000","24030000","25010000","25020000","25030000","25040000","25050000","25060000","25070000","25080000","25090000","25100000","25110000","25120000","25130000","25140000","25150000","25160000","25170000","25180000","25190000","25200000","25210000","25220000","25230000","25240000","25250000","25260000","25280000","25290000","25300000","26010000","26020000","26030000","26040000","26050000","26060000","26070000","26080000","26090000","26100000","26110000","26120000","26130000","26140000","26150000","26160000","26170000","26180000","26190000","26200000","26210000","27010000","27020000","27030000","27040000","27050000","27060000","27070000","27080000","27090000","27100000","27101951","27110000","27120000","27130000","27140000","27150000","27160000","28010000","28020000","28030000","28040000","28050000","28060000","28070000","28080000","28090000","28100000","28110000","28120000","28130000","28140000","28150000","28160000","28170000","28180000","28190000","28200000","28210000","28220000","28230000","28240000","28250000","28260000","28270000","28280000","28290000","28300000","28310000","28320000","28330000","28340000","28350000","28360000","28370000","28390000","28400000","28410000","28420000","28430000","28440000","28450000","28460000","28470000","28490000","28500000","28520000","28530000","29010000","29020000","29030000","29040000","29050000","29060000","29070000","29080000","29090000","29100000","29110000","29120000","29130000","29140000","29150000","29160000","29170000","29180000","29190000","29200000","29210000","29220000","29230000","29240000","29250000","29260000","29270000","29280000","29290000","29300000","29310000","29320000","29330000","29340000","29350000","29360000","29370000","29380000","29390000","29400000","29410000","29420000","30010000","30020000","30030000","30040000","30050000","30060000","31010000","31020000","31030000","31040000","31050000","32010000","32020000","32030000","32040000","32050000","32060000","32070000","32080000","32090000","32100000","32110000","32120000","32130000","32140000","32150000","33010000","33020000","33030000","33040000","33050000","33060000","33070000","34010000","34020000","34030000","34040000","34050000","34060000","34070000","35010000","35020000","35030000","35040000","35050000","35060000","35070000","36010000","36020000","36030000","36040000","36050000","36060000","37010000","37020000","37030000","37040000","37050000","37060000","37070000","38010000","38020000","38030000","38040000","38050000","38060000","38070000","38080000","38090000","38100000","38110000","38120000","38130000","38140000","38150000","38160000","38170000","38180000","38190000","38200000","38210000","38220000","38230000","38240000","38250000","38260000","39010000","39020000","39030000","39040000","39050000","39060000","39070000","39080000","39090000","39100000","39110000","39120000","39130000","39140000","39150000","39160000","39170000","39180000","39190000","39200000","39210000","39220000","39230000","39240000","39250000","39260000","40010000","40020000","40030000","40040000","40050000","40060000","40070000","40080000","40090000","40100000","40110000","40120000","40130000","40140000","40150000","40160000","40170000","41010000","41020000","41030000","41040000","41050000","41060000","41070000","41120000","41130000","41140000","41150000","42010000","42020000","42030000","42050000","42060000","43010000","43020000","43030000","43040000","44010000","44020000","44030000","44040000","44050000","44060000","44070000","44080000","44090000","44100000","44110000","44120000","44130000","44140000","44150000","44160000","44170000","44180000","44190000","44200000","44210000","45010000","45020000","45030000","45040000","46010000","46020000","47010000","47020000","47030000","47040000","47050000","47060000","47070000","48010000","48020000","48030000","48040000","48050000","48060000","48070000","48080000","48090000","48100000","48110000","48120000","48130000","48140000","48160000","48170000","48180000","48190000","48200000","48210000","48220000","48230000","49010000","49020000","49030000","49040000","49050000","49060000","49070000","49080000","49090000","49100000","49110000","50010000","50020000","50030000","50040000","50050000","50060000","50070000","51010000","51020000","51030000","51040000","51050000","51060000","51070000","51080000","51090000","51100000","51110000","51120000","51130000","52010000","52020000","52030000","52040000","52050000","52060000","52070000","52080000","52090000","52100000","52110000","52120000","53010000","53020000","53030000","53050000","53060000","53070000","53080000","53090000","53100000","53110000","54010000","54020000","54030000","54040000","54050000","54060000","54070000","54080000","55010000","55020000","55030000","55040000","55050000","55060000","55070000","55080000","55090000","55100000","55110000","55120000","55130000","55140000","55150000","55160000","56010000","56020000","56030000","56040000","56050000","56060000","56070000","56080000","56090000","57010000","57020000","57030000","57040000","57050000","58010000","58020000","58030000","58040000","58050000","58060000","58070000","58080000","58090000","58100000","58110000","59010000","59020000","59030000","59040000","59050000","59060000","59070000","59080000","59090000","59100000","59110000","60010000","60020000","60030000","60040000","60050000","60060000","61010000","61020000","61030000","61040000","61050000","61060000","61070000","61080000","61090000","61100000","61110000","61120000","61130000","61140000","61150000","61160000","61170000","62010000","62020000","62030000","62040000","62050000","62060000","62070000","62080000","62090000","62100000","62110000","62120000","62130000","62140000","62150000","62160000","62170000","63010000","63020000","63030000","63040000","63050000","63060000","63070000","63080000","63090000","63100000","64010000","64020000","64030000","64040000","64050000","64060000","65010000","65020000","65040000","65050000","65060000","65070000","66010000","66020000","66030000","67010000","67020000","67030000","67040000","68010000","68020000","68030000","68040000","68050000","68060000","68070000","68080000","68090000","68100000","68110000","68120000","68130000","68140000","68150000","69010000","69020000","69030000","69040000","69050000","69060000","69070000","69090000","69100000","69110000","69120000","69130000","69140000","70010000","70020000","70030000","70040000","70050000","70060000","70070000","70080000","70090000","70100000","70110000","70130000","70140000","70150000","70160000","70170000","70180000","70190000","70200000","71010000","71020000","71030000","71040000","71050000","71060000","71070000","71080000","71090000","71100000","71110000","71120000","71130000","71140000","71150000","71160000","71170000","71180000","72010000","72020000","72030000","72040000","72050000","72060000","72070000","72080000","72090000","72100000","72110000","72120000","72130000","72140000","72150000","72160000","72170000","72180000","72190000","72200000","72210000","72220000","72230000","72240000","72250000","72260000","72270000","72280000","72290000","73010000","73020000","73030000","73040000","73050000","73060000","73070000","73080000","73090000","73100000","73110000","73120000","73130000","73140000","73150000","73160000","73170000","73180000","73190000","73200000","73210000","73220000","73230000","73240000","73250000","73260000","74010000","74020000","74030000","74040000","74050000","74060000","74070000","74080000","74090000","74100000","74110000","74120000","74130000","74150000","74180000","74190000","75010000","75020000","75030000","75040000","75050000","75060000","75070000","75080000","76010000","76020000","76030000","76040000","76050000","76060000","76070000","76080000","76090000","76100000","76110000","76120000","76130000","76140000","76150000","76160000","78010000","78020000","78040000","78060000","79010000","79020000","79030000","79040000","79050000","79070000","80010000","80020000","80030000","80070000","81010000","81020000","81030000","81040000","81050000","81060000","81070000","81080000","81090000","81100000","81110000","81120000","81130000","82010000","82020000","82030000","82040000","82050000","82060000","82070000","82080000","82090000","82100000","82110000","82120000","82130000","82140000","82150000","83010000","83020000","83030000","83040000","83050000","83060000","83070000","83080000","83090000","83100000","83110000","84010000","84020000","84030000","84040000","84050000","84060000","84070000","84080000","84090000","84100000","84110000","84120000","84130000","84140000","84150000","84160000","84170000","84180000","84190000","84200000","84210000","84220000","84230000","84240000","84250000","84260000","84269900","84270000","84280000","84281080","84290000","84300000","84310000","84320000","84330000","84340000","84350000","84360000","84370000","84380000","84390000","84400000","84410000","84420000","84430000","84440000","84450000","84460000","84470000","84480000","84490000","84500000","84510000","84520000","84530000","84540000","84550000","84560000","84570000","84580000","84590000","84600000","84610000","84620000","84630000","84640000","84650000","84660000","84670000","84680000","84700000","84710000","84720000","84730000","84740000","84750000","84760000","84770000","84780000","84790000","84800000","84810000","84820000","84830000","84840000","84860000","84870000","85010000","85020000","85030000","85040000","85050000","85060000","85070000","85080000","85090000","85100000","85110000","85120000","85130000","85140000","85150000","85160000","85170000","85180000","85190000","85210000","85220000","85230000","85250000","85260000","85270000","85280000","85290000","85300000","85310000","85320000","85330000","85340000","85350000","85360000","85370000","85380000","85390000","85400000","85410000","85420000","85430000","85440000","85450000","85460000","85470000","85480000","86010000","86020000","86030000","86040000","86050000","86060000","86070000","86080000","86090000","87010000","87020000","87022000","87023000","87024000","87029000","87030000","87032000","87033000","87034000","87035000","87036000","87037000","87038000","87039000","87040000","87050000","87060000","87070000","87080000","87090000","87100000","87110000","87111000","87116010","87116090","87119000","87120000","87130000","87140000","87142000","87150000","87160000","88010000","88020000","88030000","88040000","88050000","89010000","89020000","89030000","89040000","89050000","89060000","89070000","89080000","90010000","90013000","90014041","90015041","90020000","90030000","90040000","90049010","90050000","90060000","90070000","90080000","90100000","90110000","90120000","90130000","90140000","90150000","90160000","90170000","90180000","90190000","90192000","90200000","90210000","90211010","90220000","90230000","90240000","90250000","90251120","90260000","90270000","90280000","90290000","90300000","90310000","90320000","90330000","91010000","91020000","91030000","91040000","91050000","91060000","91070000","91080000","91090000","91100000","91110000","91120000","91130000","91140000","92010000","92020000","92050000","92060000","92070000","92080000","92090000","93010000","93020000","93030000","93040000","93050000","93060000","93070000","94010000","94020000","94030000","94040000","94050000","94060000","95030000","95040000","95050000","95060000","95070000","95080000","96010000","96020000","96030000","96040000","96050000","96060000","96070000","96080000","96090000","96100000","96110000","96120000","96130000","96140000","96150000","96160000","96170000","96180000","96190000","96200000","97010000","97020000","97030000","97040000","97050000","97060000","99901000","99980000"};
            List<string> partidasIpsiList = new List<string>(partidasIpsi);

            float[] importesIpsi = {0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,4.0F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,10.0F,10.0F,10.0F,10.0F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,4.0F,4.0F,4.0F,4.0F,4.0F,0.5F,0.5F,0.5F,10.0F,4.0F,4.0F,4.0F,4.0F,4.0F,10.0F,0.5F,0.5F,0.5F,0.5F,0.5F,10.0F,10.0F,10.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,0.5F,4.0F,4.0F,4.0F,4.0F,0.5F,0.5F,0.5F,10.0F,4.0F,10.0F,4.0F,10.0F,4.0F,10.0F,10.0F,10.0F,10.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,4.0F,10.0F,10.0F,10.0F,0.5F,7.0F,7.0F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,10.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,0.5F,0.5F,0.5F,0.5F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,0.5F,7.0F,10.0F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,0.5F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,0.5F,0.5F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,7.0F,7.0F,7.0F,5.0F,5.0F,5.0F,5.0F,5.0F,5.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,7.0F,7.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,7.0F,7.0F,7.0F,10.0F,7.0F,10.0F,10.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,7.0F,10.0F,7.0F,7.0F,7.0F,0.5F,7.0F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,0.5F,10.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,10.0F,3.0F,3.0F,0.5F,3.0F,10.0F,5.0F,5.0F,3.0F,3.0F,3.0F,3.0F,0.5F,3.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,3.0F,0.5F,0.5F,0.5F,0.5F,0.5F,10.0F,0.5F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,0.5F,7.0F,0.5F,7.0F,7.0F,7.0F,7.0F,7.0F,10.0F,0.5F,0.5F,0.5F,10.0F,10.0F,10.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,5.0F,10.0F,5.0F,5.0F,0.5F,5.0F,5.0F,10.0F,10.0F,10.0F,5.0F,7.0F,7.0F,7.0F,10.0F,10.0F,10.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,7.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F,10.0F};
            List<float> importesIpsiList = new List<float>(importesIpsi);



            foreach (var input in partidasgInputList)
            {
                int found = -1;
                string cadena = "";

                //buscamos en la lista de partidasIpsi si está esa partida con los 8 digitos
                found = partidasIpsiList.IndexOf(input.TaricNumber);
                if(found != -1){
                    porcentaje = importesIpsiList[found].ToString(new CultureInfo("es-ES"));
                } else {
                    //si no lo encuentra buscamos con 6 + 00
                    found = partidasIpsiList.IndexOf(input.TaricNumber.Substring(0,6)+"00");
                    cadena = input.TaricNumber.Substring(0,6)+"00";
                     if(found != -1){
                        porcentaje = importesIpsiList[found].ToString(new CultureInfo("es-ES"));
                    } else {
                        //si no lo encuentra buscamos con 4 + 00
                        cadena = input.TaricNumber.Substring(0,4)+"0000";
                        found = partidasIpsiList.IndexOf(input.TaricNumber.Substring(0,4)+"0000");
                        if(found != -1){
                            porcentaje = importesIpsiList[found].ToString(new CultureInfo("es-ES"));
                        } else {
                        //si no, con 2 +00
                            cadena = input.TaricNumber.Substring(0,2)+"000000";
                            found = partidasIpsiList.IndexOf(input.TaricNumber.Substring(0,2)+"000000");
                            if(found != -1){
                                porcentaje = importesIpsiList[found].ToString(new CultureInfo("es-ES"));

                            } else {
                                //si no, ponemos 0
                                porcentaje = "0";
                            }
                        }
                    }

                }       

                if(input.Price > 0){
                    builder.AppendLine($"{input.TaricNumber};{input.Description};{porcentaje};{input.Price.ToString(new CultureInfo("es-ES"))};{numberPercentaje(input.Price, Decimal.Parse(porcentaje, new CultureInfo("es-ES")))}");
                }

            }


            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", "expedientes");
        }


        [HttpPost]
        [Route("convert-aes-csv")]
        public async Task<IActionResult> ConvertAesCsv(IFormFile file)
        {
            var base64 = await ReadFormFileAsync(file);
            var blob = Convert.FromBase64String(base64);
            var json = Encoding.UTF8.GetString(blob);
            
            Root root = JsonConvert.DeserializeObject<Root>(json);


            var fileList = new List<StringBuilder>();
            
            foreach (var exportacion in root.duas.exportaciones)
            {
                var cliente = root.clientes.Find(c => c.id == exportacion.cliente_id);
                var remitente = root.remitentes.Find(c => c.id == exportacion.remitente_id);
                var expedidorNombre = cliente.nombre;
                var expedidorNif = cliente.nif;
                var expedidorDireccion = cliente.direccion;
                var expedidorCodigoPostalEspana = cliente.codigo_postal_espana;
                var expedidorLocalidad = cliente.localidad;
                var expedidorPais = cliente.pais;
                
                var destinatarioNombre = remitente.nombre;
                var destinatarioEori = remitente.eori;
                var destinatarioDireccion = remitente.direccion;
                var destinatarioCodigoPostal = remitente.codigo_postal;
                var destinatarioLocalidad = remitente.localidad;
                var destinatarioPais = remitente.pais;
                
                var bultos = exportacion.partidas.Sum(p=>p.embalajes.Sum(e=>Convert.ToInt32(e.cantidad)));
                var totalGrossWeight = exportacion.partidas.Sum(p=>decimal.Parse(p.masa_bruta, new CultureInfo("es-ES")));
                var totalNetWeight = exportacion.partidas.Sum(p=>decimal.Parse(p.masa_neta, new CultureInfo("es-ES")));
                var referencia = exportacion.numero_referencia_c7;
                var totalPrice = exportacion.partidas.Sum(p=>decimal.Parse(p.cantidad_divisas, new CultureInfo("es-ES")));
                
                var builder = new StringBuilder();

                
                var cabecera =
                    $"1;E;EX;A Normal;;2911;{expedidorNombre};{expedidorNif};{expedidorDireccion};{expedidorCodigoPostalEspana};{expedidorLocalidad};{expedidorPais};{destinatarioNombre};" +
                    $"{destinatarioEori};{destinatarioDireccion};{destinatarioCodigoPostal};{destinatarioLocalidad};{destinatarioPais};ES;XL;;0;CIF;MELILLA;" +
                    $"M/N RUSADIR;CY;EUROS;11;1 Maritimo;ES002911;ES002941;AGPTLS;{bultos};{totalGrossWeight};{totalNetWeight};{referencia};ESA11364015;" +
                    $"{totalPrice};;ESA11364015;;;;;;;;;;;;;;;;;;;;;;;;ES;;;11";
                
                builder.AppendLine(cabecera);
                foreach (var partida in exportacion.partidas)
                {
                    var row =
                        $"{partida.embalajes.Sum(e=>Convert.ToInt32(e.cantidad))};{partida.masa_bruta};{partida.masa_neta};{partida.descripcion_mercancia};{partida.tipo_unidades_adicionales};" +
                        $"{partida.cantidad_unidades_adicionales};{partida.codigo_nc};{partida.cantidad_divisas};;ES;{partida.provincia_origen};;;10.00;;;;";

                    var documentosRow = "";
                     foreach (var partidaDocumento in partida.documentos)
                     {
                         string newDateStr = "";
                         if (partidaDocumento.fecha!=null)
                         {
                             DateTime date = DateTime.ParseExact(partidaDocumento.fecha, "yyyy-MM-dd",
                                 CultureInfo.InvariantCulture);
                             newDateStr = date.ToString("dd-MM-yyyy");
                         }
                         documentosRow+= $"{partidaDocumento.codigo_documento};{partidaDocumento.numero};{newDateStr};";
                     }

                    builder.AppendLine(row+documentosRow);


                }
                fileList.Add(builder);
            }
            
            // create a zip file
            var zipStream = new MemoryStream();
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
            {
                for (int i = 0; i < fileList.Count; i++)
                {
                    
                    var entry = archive.CreateEntry($"expediente_{i}.csv");
                    using (var entryStream = entry.Open())
                    using (var streamWriter = new StreamWriter(entryStream))
                    {
                        streamWriter.Write(fileList[i]);
                    }
                }
            }
            
            zipStream.Seek(0, SeekOrigin.Begin);
            
            // return zipStream.ToArray();
            return File(zipStream, "application/zip", $"Dateien Exportieren_{DateTime.UtcNow.ToShortDateString()}.zip" );


        }



        string TaricNumberValidation(string taricNumber)
     {
         if (taricNumber.Length != 10)
         {
             for (int i = 10-taricNumber.Length; i >= 0; i--)
             {
                 taricNumber = "0" + taricNumber;
             }
         }
         return taricNumber;
     }

        private string numberPercentaje(decimal inputPrice, Decimal percentaje)
        {
            return (inputPrice * percentaje / 100).ToString(new CultureInfo("es-ES"));
        }


        private string GrossNetZero(string input1, string input2)
        {
            return Decimal.Parse(input1) == 0 ? input2 : input1;
        }


        public static async Task<string> ReadFormFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return await Task.FromResult((string)null);
            }

            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                return await reader.ReadToEndAsync();
            }
        }
    }

}

public class TotalLogisticInput
{
    public TotalLogisticInput(string taricNumber, string countryOrigin, string currency,
        string price, string grossWeight, string netWeight, string boxes, string type, string traid, string regimen, string description)
    {
        var cul = new CultureInfo("es-ES");

        TaricNumber = taricNumber;
        Description = CsvUtils.RemoveSpecialCharacters(description);
        CountryOrigin = countryOrigin;
        Currency = currency;
        Price = Decimal.Parse(price?.Replace(".",","), cul);
        GrossWeight = Decimal.ToInt32(Decimal.Parse(grossWeight, cul));
        NetWeight =   Decimal.Parse(netWeight?.Replace(".",","), cul);
        Boxes = boxes;
        Type = type;
        Traid = traid;
        Regimen = regimen;
        capituloTaric = TaricNumber.Substring(0,4); //añado el capítulo que parte de taricNumber (4 primeros dígitos)
        TaricMayorValor = TaricNumber; 
        PriceMayorValor = Price;

    }

   

    public string TaricNumber { get; set; }
    public string Description { get; set; }
    public string CountryOrigin { get; set; }
    public string Currency { get; set; }
    public decimal Price { get; set; }
    public int GrossWeight { get; set; }
    public decimal NetWeight { get; set; }
    public string Boxes { get; set; }
    public string Type { get; set; }
    public string Traid { get; set; }
    public string Regimen { get; set; }

// añadimos capítulo taric, que son los 4 primeros dígitos del código taric
    public string capituloTaric { get; set; }

//añadimos el código del que tiene mayor valor
    public string TaricMayorValor { get; set; }
        public decimal PriceMayorValor { get; set; }


}