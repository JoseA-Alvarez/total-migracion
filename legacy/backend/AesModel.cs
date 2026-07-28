using System;
using System.Collections.Generic;
namespace api.Controllers.TotalLogistic;
// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class AgentesCadenaSuministro
    {
        public string codigo_funcion { get; set; }
        public string identificador { get; set; }
    }

    public class CamposPersonalizados
    {
    }

    public class Cliente
    {
        public List<object> firmantes { get; set; }
        public List<object> avisos { get; set; }
        public List<object> avales { get; set; }
        public List<object> certificados { get; set; }
        public int? id { get; set; }
        public string nombre { get; set; }
        public string codigo { get; set; }
        public string nif { get; set; }
        public object prefijo_telefono { get; set; }
        public object numero_telefono { get; set; }
        public object extension_telefono { get; set; }
        public object numero_fax { get; set; }
        public string direccion { get; set; }
        public string localidad { get; set; }
        public string codigo_postal_espana { get; set; }
        public string codigo_provincia { get; set; }
        public string clave_declarante { get; set; }
        public string garantia { get; set; }
        public string aduana_habitual { get; set; }
        public object forma_pago { get; set; }
        public string pais { get; set; }
        public string codigo_postal_cee { get; set; }
        public object nombre_provincia { get; set; }
        public string cuenta_contable { get; set; }
        public object nombre_facturacion { get; set; }
        public object direccion_facturacion { get; set; }
        public object localidad_facturacion { get; set; }
        public object codigo_postal_facturacion { get; set; }
        public string nombre_provincia_facturacion { get; set; }
        public string recargo_equivalencia { get; set; }
        public string linea1_casilla14 { get; set; }
        public object linea2_casilla14 { get; set; }
        public object forma_pago2 { get; set; }
        public int? tipo_receptor_transito { get; set; }
        public int? acogido_domiciliacion { get; set; }
        public int? recapitulativos_exportacion { get; set; }
        public object autorizacion { get; set; }
        public object codigo_expedidor_autorizado { get; set; }
        public int? usar_sello_expedidor { get; set; }
        public object ubicacion_expedidor { get; set; }
        public object modo_pago { get; set; }
        public string e_mail { get; set; }
        public object garantia_cabildo { get; set; }
        public object garantia_transito { get; set; }
        public string e_mail2 { get; set; }
        public string eori { get; set; }
        public int? plazo_cobro { get; set; }
        public int? iva_diferido { get; set; }
        public string tipo_persona { get; set; }
        public string numero_calle { get; set; }
        public object centro_comex { get; set; }
        public int? intermediario_id { get; set; }
    }

    public class ContenedoresPrecinto
    {
        public string contenedor { get; set; }
        public object precintos { get; set; }
    }

    public class Documento
    {
        public List<object> nrcs { get; set; }
        public string codigo_documento { get; set; }
        public string fecha { get; set; }
        public string numero { get; set; }
        public object es_ue { get; set; }
        public object tipo_unidades { get; set; }
        public object cantidad_unidades { get; set; }
        public object divisa { get; set; }
        public object importe { get; set; }
        public object identidad { get; set; }
        public object numero_linea { get; set; }
        public object nombre_emisor { get; set; }
        public int? tipo { get; set; }
    }

    public class DocumentosPrecedente
    {
        public string tipo { get; set; }
        public string referencia { get; set; }
        public object partida { get; set; }
        public object fecha { get; set; }
        public string tipo_unidades { get; set; }
        public string cantidad_unidades { get; set; }
        public object texto_c40 { get; set; }
    }

    public class Duas
    {
        public List<Exportacione> exportaciones { get; set; } // cada esto es un csv
    }

    public class Dv1
    {
        public object v11b { get; set; }
        public object v13a { get; set; }
        public object v13b { get; set; }
        public object v13c { get; set; }
        public object v14a { get; set; }
        public object v14b { get; set; }
        public object v14c { get; set; }
        public object v14d { get; set; }
        public object v15 { get; set; }
        public object v16 { get; set; }
        public object v17a { get; set; }
        public object v17b { get; set; }
        public object v17c { get; set; }
        public object v19 { get; set; }
        public object v20 { get; set; }
        public object v21 { get; set; }
        public object v22 { get; set; }
    }

    public class Embalaje
    {
        public List<Marca> marcas { get; set; }
        public string tipo { get; set; }
        public string cantidad { get; set; }
        public object cantidad_restante { get; set; }
        public string es_interno_o_externo { get; set; }
        public object piezas { get; set; }
        public CamposPersonalizados campos_personalizados { get; set; }
    }

    public class EnviosExportacionXml
    {
        public List<object> errores { get; set; }
        public string tipo { get; set; }
        public int? version { get; set; }
        public DateTime? fecha_envio { get; set; }
        public int? es_test { get; set; }
        public string identificador_transaccion { get; set; }
        public string codigo_respuesta { get; set; }
        public string descripcion_respuesta { get; set; }
        public DateTime? fecha_respuesta { get; set; }
        public string csv { get; set; }
        public string codigo_operacion { get; set; }
        public object descripcion_anulacion { get; set; }
        public DateTime? fecha_presentacion { get; set; }
        public string numero_registro { get; set; }
        public DateTime? fecha_registro { get; set; }
        public int? circuito { get; set; }
        public string numero_levante { get; set; }
        public DateTime? fecha_levante { get; set; }
        public object circuito_atc { get; set; }
        public string criterio_despacho { get; set; }
        public object flag_copias_impresion { get; set; }
        public object csv_t2lf { get; set; }
        public object fecha_anulacion { get; set; }
        public string flag_directa_indirecta { get; set; }
    }

    public class Exportacione
    {
        public string aduana_salida { get; set; }
        public object fecha_salida { get; set; }
        public List<Partida> partidas { get; set; }// lineas del csv
        public List<Dv1> dv1 { get; set; }
        public List<object> eur1 { get; set; }
        public List<object> atr1 { get; set; }
        public List<ContenedoresPrecinto> contenedores_precintos { get; set; }
        public List<TransportesAduana> transportes_aduana { get; set; }
        public List<Documento> documentos { get; set; }
        public List<object> informacion_adicional { get; set; }
        public List<AgentesCadenaSuministro> agentes_cadena_suministro { get; set; }
        public List<EnviosExportacionXml> envios_exportacion_xml { get; set; }
        public List<object> avales { get; set; }
        public List<object> precintos { get; set; }
        public List<object> carpetas { get; set; }
        public List<object> casilla_j { get; set; }
        public List<object> costes { get; set; }
        public int? id { get; set; }
        public int? version { get; set; }
        public int? completo { get; set; }
        public DateTime? fecha_creacion { get; set; }
        public object fecha_modificacion { get; set; }
        public string nombre_usuario_ultima_modificacion { get; set; }
        public object fecha_impresion { get; set; }
        public DateTime? fecha_registro { get; set; }
        public object fecha_pago { get; set; }
        public string numero_registro { get; set; }
        public int? tipo { get; set; }
        public int? es_plantilla { get; set; }
        public string expediente { get; set; }
        public object factura { get; set; }
        public string referencia_grupo { get; set; }
        public object fecha_factura { get; set; }
        public string observaciones { get; set; }
        public string aduana_despacho { get; set; }
        public object aduana_presentacion { get; set; }
        public object clave_declarante { get; set; }
        public string modo_transporte_frontera { get; set; }
        public string identidad_transporte_frontera { get; set; }
        public string pais_transporte_frontera { get; set; }
        public object identidad_transporte_aduana { get; set; }
        public string pais_exportacion { get; set; }
        public string tiene_contenedores { get; set; }
        public object titulo_transporte { get; set; }
        public string total_bultos { get; set; }
        public object tipo_documento_cargo { get; set; }
        public object numero_documento_cargo { get; set; }
        public object fecha_documento_cargo { get; set; }
        public string declaracion_1 { get; set; }
        public string declaracion_2 { get; set; }
        public object declaracion_3 { get; set; }
        public object pais_origen { get; set; }
        public string pais_destino { get; set; }
        public object provincia_destino { get; set; }
        public string condiciones_entrega { get; set; }
        public object lugar_entrega { get; set; }
        public string naturaleza_transaccion { get; set; }
        public object codigo_un { get; set; }
        public string texto_entrega { get; set; }
        public object pais_entrega { get; set; }
        public string medio_transporte_frontera { get; set; }
        public object tipo_deposito { get; set; }
        public object deposito { get; set; }
        public string pais_ubicacion { get; set; }
        public string tipo_ubicacion { get; set; }
        public string localizacion { get; set; }
        public object identificador_adicional { get; set; }
        public object deposito_ubc { get; set; }
        public string numero_referencia_c7 { get; set; }
        public object garantia_1 { get; set; }
        public object garantia_2 { get; set; }
        public object garantia_3 { get; set; }
        public string divisa { get; set; }
        public string cambio_divisa { get; set; }
        public object numero_factura { get; set; }
        public object fecha_numero_factura { get; set; }
        public int? es_simplificado { get; set; }
        public object nombre_pais_destino { get; set; }
        public object fecha_titulo_transporte { get; set; }
        public string modo_transporte_interior { get; set; }
        public string nombre_pais_exportacion { get; set; }
        public object nombre_pais_origen { get; set; }
        public object clave_declarante_cabildo { get; set; }
        public int? estado_edi { get; set; }
        public object numero_edi { get; set; }
        public int? circuito { get; set; }
        public string numero_levante { get; set; }
        public DateTime? fecha_levante { get; set; }
        public DateTime? fecha_envio { get; set; }
        public DateTime? fecha_recepcion { get; set; }
        public object fecha_limite { get; set; }
        public object numero_envio { get; set; }
        public string criterio_despacho { get; set; }
        public object flag_copias_impresion { get; set; }
        public object circuito_canarias { get; set; }
        public object flag_estado_garantia { get; set; }
        public object fecha_recapitulacion { get; set; }
        public int? es_recapitulativo { get; set; }
        public int? autorizacion_por_operacion { get; set; }
        public object fecha_pago_atc { get; set; }
        public int? flag_datos_seguridad { get; set; }
        public string lista_paises_enrutamiento { get; set; }
        public int? metodo_pago_transporte { get; set; }
        public int? indicador_circunstancias { get; set; }
        public string nombre_usuario_declarante { get; set; }
        public object mrn_predua { get; set; }
        public int? estado_pdc { get; set; }
        public string e_mail { get; set; }
        public object e_mail_alternativo { get; set; }
        public string contacto_telefono { get; set; }
        public string contacto_nombre { get; set; }
        public object motivo_anulacion { get; set; }
        public object flag_directa_indirecta { get; set; }
        public object dua_rectificado_id { get; set; }
        public object dua_rectificativo_id { get; set; }
        public object agente_id { get; set; }
        public int? remitente_id { get; set; }
        public object proveedor_dv1_id { get; set; }
        public int? cliente_id { get; set; }
        public object intermediario_id { get; set; }
        public object representante_fiscal_id { get; set; }
        public int? transportista_id { get; set; }
        public int? expedidor_seguridad_id { get; set; }
        public CamposPersonalizados campos_personalizados { get; set; }
        public string divisa_iso { get; set; }
        public List<object> envios_edi { get; set; }
        public List<object> envios { get; set; }
    }

    public class InformacionAdicional
    {
        public string codigo { get; set; }
        public object es_ue { get; set; }
        public object descripcion { get; set; }
    }

    public class Marca
    {
        public string marca { get; set; }
    }

    public class Partida
    {
        public List<ContenedoresPrecinto> contenedores_precintos { get; set; }
        public List<Documento> documentos { get; set; }
        public List<DocumentosPrecedente> documentos_precedentes { get; set; }
        public List<InformacionAdicional> informacion_adicional { get; set; }
        public List<object> agentes_cadena_suministro { get; set; }
        public List<object> unidades { get; set; }
        public List<object> tributos { get; set; }
        public List<Embalaje> embalajes { get; set; }
        public List<object> bastidores { get; set; }
        public List<object> notas { get; set; }
        public object documento_cargo_c40 { get; set; }
        public string masa_bruta { get; set; }
        public string masa_neta { get; set; }
        public string cantidad_divisas { get; set; }
        public string cantidad_euros { get; set; }
        public string precio { get; set; }
        public string valor_estadistico { get; set; }
        public string provincia_origen { get; set; }
        public string pais_origen { get; set; }
        public string codigo_nc { get; set; }
        public string descripcion_mercancia { get; set; }
        public object codigo_adicional { get; set; }
        public string tipo_unidades_adicionales { get; set; }
        public string cantidad_unidades_adicionales { get; set; }
        public string regimen_solicitado_precedente { get; set; }
        public object regimen_comunitario_nacional { get; set; }
        public object codigo_indicaciones_especiales { get; set; }
        public object texto_indicaciones_especiales1 { get; set; }
        public object texto_indicaciones_especiales2 { get; set; }
        public object autorizacion { get; set; }
        public string adiciones { get; set; }
        public string deducciones { get; set; }
        public int? observaciones_arancelarias { get; set; }
        public int? observaciones_arancelarias_2 { get; set; }
        public object regimen_comunitario_nacional2 { get; set; }
        public object recargo { get; set; }
        public object modalidad_pago_recargo { get; set; }
        public object codigo_restitucion { get; set; }
        public object regimen_comunitario_nacional3 { get; set; }
        public string deducciones_base_iva { get; set; }
        public object codigo_adicional2 { get; set; }
        public string tipo_documento_cargo { get; set; }
        public string numero_documento_cargo { get; set; }
        public object fecha_documento_cargo { get; set; }
        public object partida_documento_cargo { get; set; }
        public string codigo_onu { get; set; }
        public string codigo_cus { get; set; }
        public object numero_referencia_c7 { get; set; }
        public object texto_c31_bultos { get; set; }
        public object texto_c44 { get; set; }
        public object numero_bastidores_ddt { get; set; }
        public object expedidor_partida_id { get; set; }
        public object destinatario_partida_id { get; set; }
        public object tipo_unidades_deposito { get; set; }
        public object cantidad_unidades_deposito { get; set; }
        public CamposPersonalizados campos_personalizados { get; set; }
    }

    public class Remitente
    {
        public List<object> avisos { get; set; }
        public List<object> certificados { get; set; }
        public int? id { get; set; }
        public string nombre { get; set; }
        public string codigo { get; set; }
        public object prefijo_telefono { get; set; }
        public object numero_telefono { get; set; }
        public object extension_telefono { get; set; }
        public object numero_fax { get; set; }
        public string direccion { get; set; }
        public string localidad { get; set; }
        public string codigo_postal { get; set; }
        public string nombre_provincia { get; set; }
        public string pais { get; set; }
        public string identificacion_fiscal { get; set; }
        public string eori { get; set; }
        public int? proc_simplificado_canarias { get; set; }
        public string e_mail { get; set; }
        public object tipo_persona { get; set; }
        public object numero_calle { get; set; }
    }

    public class Root
    {
        public List<Remitente> remitentes { get; set; }
        public List<Cliente> clientes { get; set; }
        public List<object> agentes { get; set; }
        public Duas duas { get; set; }
    }

    public class TransportesAduana
    {
        public string medio { get; set; }
        public string identidad { get; set; }
        public string pais { get; set; }
    }

