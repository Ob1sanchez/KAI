using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardLibrary", menuName = "KAI/Card Library")]
public class CardLibrary : ScriptableObject
{
    public List<CardData> allCards = new List<CardData>();

    public List<CardData> CreateCardsForFaction(Faction faction)
    {
        switch (faction)
        {
            case Faction.Red_Ash:       return CreateRedAshCards();
            case Faction.Blue_Ethereal: return CreateBlueEtherealCards();
            case Faction.White_Order:   return CreateWhiteOrderCards();
            case Faction.Green_Weavers: return CreateGreenWeaversCards();
            default:                    return CreateRedAshCards();
        }
    }

    // ============================================================
    // 🔴 HIJOS DE LA CENIZA (Red_Ash) - 40 cartas
    // ============================================================
    public List<CardData> CreateRedAshCards()
    {
        List<CardData> cards = new List<CardData>();

        cards.Add(Card("Recluta de Escoria", Faction.Red_Ash, CardType.Unit, 1, 2, 1, Keyword.None, "Sin efecto.", "En la ceniza no hay reclutas; solo quien aguanta el primer corte."));
        cards.Add(Card("Corredor de Brasas", Faction.Red_Ash, CardType.Unit, 1, 1, 2, Keyword.Blast, "Gana +1 ATK este turno si el Portador rival recibió daño.", "Cruza el carril antes de que el humo decida quién vive.", hasBlast: true));
        cards.Add(Card("Vigía de Tizón", Faction.Red_Ash, CardType.Unit, 1, 1, 3, Keyword.Guard, "—", "No protege la ciudad; protege el ángulo de tu espada.", hasGuard: true));
        cards.Add(Card("Corte Seco", Faction.Red_Ash, CardType.Spell, 1, 0, 0, Keyword.Fast, "Inflige 2 daño a una unidad herida.", "Donde ya sangra la armadura, el acero no duda.", isFast: true, spellDmg: 2));
        cards.Add(Card("Tajo de Desafío", Faction.Red_Ash, CardType.Spell, 1, 0, 0, Keyword.Fast, "Inflige 1 daño a una unidad o al Portador rival.", "Un corte rápido basta para marcar el territorio.", isFast: true, spellDmg: 1));
        cards.Add(Card("Faja de Cenicero", Faction.Red_Ash, CardType.Artifact, 1, 0, 0, Keyword.None, "La unidad equipada gana +1 ATK.", "Cuero curtido en hoguera; no resbala ni con sudor.", isEquipment: true, bonusAtk: 1));
        cards.Add(Card("Duelista de Carbón", Faction.Red_Ash, CardType.Unit, 2, 3, 2, Keyword.None, "Al atacar a una unidad, gana +1 ATK hasta el fin del turno.", "El duelo no empieza al chocar; empieza al mirar el hueco."));
        cards.Add(Card("Azote de Llanura", Faction.Red_Ash, CardType.Unit, 2, 2, 3, Keyword.None, "Al destruir una unidad rival, inflige 1 daño al Portador rival.", "Cada cadáver en el carril es un aviso para el trono."));
        cards.Add(Card("Escudero del Cráter", Faction.Red_Ash, CardType.Unit, 2, 2, 4, Keyword.Guard, "—", "Clava el hierro en la grieta y deja que el mundo se estrelle.", hasGuard: true));
        cards.Add(Card("Hostigador de Pavesa", Faction.Red_Ash, CardType.Unit, 2, 2, 2, Keyword.Blast, "—", "Entra, rasga el ritmo del rival y desaparece en el polvo.", hasBlast: true));
        cards.Add(Card("Juramentado sin Nombre", Faction.Red_Ash, CardType.Unit, 2, 2, 2, Keyword.None, "Si controlas otra unidad Hijo de la Ceniza además de esta, +1/+1.", "Nadie recuerda su apellido; todos recuerdan su fila."));
        cards.Add(Card("Marca de Sangre", Faction.Red_Ash, CardType.Spell, 2, 0, 0, Keyword.None, "Una unidad gana +2 ATK este turno; si no ha atacado, ataca ya.", "No es una orden: es una deuda cobrada en voz alta.", spellBuffAtk: 2));
        cards.Add(Card("Chispa de Reto", Faction.Red_Ash, CardType.Spell, 2, 0, 0, Keyword.Fast, "Inflige 2 daño a una unidad; si muere por ello, roba 1 carta.", "Responde al turno rival con el mismo idioma: hierro.", isFast: true, spellDmg: 2));
        cards.Add(Card("Grillete de Escoria", Faction.Red_Ash, CardType.Artifact, 2, 0, 0, Keyword.None, "La unidad equipada gana +2 ATK y -1 HP.", "Te ata al combate; te impide retroceder.", isEquipment: true, bonusAtk: 2, bonusHealth: -1));
        cards.Add(Card("Segador de Ceniza", Faction.Red_Ash, CardType.Unit, 3, 4, 3, Keyword.None, "Al entrar, inflige 1 daño a todas las unidades dañadas.", "Donde el fuego ya pasó, la cosecha es inmediata."));
        cards.Add(Card("Rompefilas de Hierro", Faction.Red_Ash, CardType.Unit, 3, 3, 4, Keyword.None, "Sus ataques ignoran Guardia si el rival controla 2+ unidades.", "Si cierran el paso, abrimos otro carril con el pecho."));
        cards.Add(Card("Bastión de Escoria", Faction.Red_Ash, CardType.Unit, 3, 2, 5, Keyword.Guard, "Al recibir daño de un ataque, inflige 1 daño al atacante.", "Un muro que devuelve el golpe enseña mejores modales.", hasGuard: true));
        cards.Add(Card("Esquirla de Duelo", Faction.Red_Ash, CardType.Unit, 3, 4, 3, Keyword.None, "Al entrar, inflige 1 daño a tu Portador y destruye 1 Artefacto rival.", "Rompes su hierro pagando el peaje con tu propia sangre."));
        cards.Add(Card("Furia de Pira", Faction.Red_Ash, CardType.Spell, 3, 0, 0, Keyword.None, "Todas tus unidades ganan +1 ATK este turno.", "Cuando el humo sube, nadie calcula el retorno.", spellBuffAtk: 1));
        cards.Add(Card("Rompeforjas", Faction.Red_Ash, CardType.Spell, 3, 0, 0, Keyword.None, "Destruye un Artefacto rival; si era Equipo, inflige 2 daño a su unidad.", "Sin filigrana ni acero prestado, solo queda el hueso.", spellDmg: 2));
        cards.Add(Card("Yunque de Sangre", Faction.Red_Ash, CardType.Artifact, 3, 0, 0, Keyword.None, "Tus unidades equipadas ganan +1 HP.", "Forjado donde el metal se enfría con vapor de huesos.", isPassive: true, bonusHealth: 1));
        cards.Add(Card("Hoja del Desterrado", Faction.Red_Ash, CardType.Artifact, 3, 0, 0, Keyword.None, "La unidad equipada gana +3 ATK y no puede defender.", "No sirve para guardar la espalda; solo para quitar la cabeza.", isEquipment: true, bonusAtk: 3, preventsDefend: true));
        cards.Add(Card("Verdugo de la Herida", Faction.Red_Ash, CardType.Unit, 4, 5, 4, Keyword.None, "Al entrar, inflige 2 daño a una unidad rival ya dañada.", "Rematar no es crueldad; es terminar el rito."));
        cards.Add(Card("Campeón de Brasas", Faction.Red_Ash, CardType.Unit, 4, 4, 5, Keyword.None, "Al final de tu turno, inflige 2 daño al Portador rival.", "Mientras respire en el tablero, el reloj corre en tu contra."));
        cards.Add(Card("Muralla de Tizón", Faction.Red_Ash, CardType.Unit, 4, 3, 6, Keyword.Guard, "—", "La Orden lo llama contención; nosotros, trinchera.", hasGuard: true));
        cards.Add(Card("Jinete de la Pavesa", Faction.Red_Ash, CardType.Unit, 4, 4, 3, Keyword.Blast, "Al atacar, inflige 1 daño a unidades adyacentes del rival.", "El galope parte la línea antes de que el choque cierre.", hasBlast: true));
        cards.Add(Card("Duelo a Muerte", Faction.Red_Ash, CardType.Spell, 4, 0, 0, Keyword.None, "Dos unidades (tuya y rival) se infligen su ATK; ignora Guardia.", "Sin jueces, sin tregua, sin testigos que sobrevivan.", spellDmg: 1));
        cards.Add(Card("Lluvia de Cinders", Faction.Red_Ash, CardType.Spell, 4, 0, 0, Keyword.None, "Inflige 2 daño a cada unidad enemiga.", "Si todos arden, el carril deja de importar.", spellDmg: 2));
        cards.Add(Card("Cinturón del Conquistador", Faction.Red_Ash, CardType.Artifact, 4, 0, 0, Keyword.None, "La unidad equipada gana +2/+2; al matar, roba 1 carta.", "Quien toma el trofeo, toma también el siguiente duelo.", isEquipment: true, bonusAtk: 2, bonusHealth: 2));
        cards.Add(Card("Caudillo de Ceniza", Faction.Red_Ash, CardType.Unit, 5, 6, 5, Keyword.None, "Tus otras unidades ganan +1 ATK mientras esté en juego.", "No pide lealtad; exige que no mires atrás."));
        cards.Add(Card("Coloso de Escoria", Faction.Red_Ash, CardType.Unit, 5, 5, 7, Keyword.Guard, "Al entrar, destruye un Artefacto (Equipo o Pasivo) rival.", "Aplasta la filigrana y deja solo la carne.", hasGuard: true));
        cards.Add(Card("Ejecutor del Abismo", Faction.Red_Ash, CardType.Unit, 5, 6, 4, Keyword.None, "Si el Portador rival tiene 10 o menos HP, gana +2 ATK.", "El olor a derrota acelera su paso."));
        cards.Add(Card("Llamarada de Honor", Faction.Red_Ash, CardType.Spell, 5, 0, 0, Keyword.None, "Inflige 4 daño a una unidad y 2 al Portador rival.", "Una descarga limpia para quien no quiso arrodillarse.", spellDmg: 4));
        cards.Add(Card("Altar de la Herida Abierta", Faction.Red_Ash, CardType.Artifact, 5, 0, 0, Keyword.None, "1 vez/turno, al morir una unidad en combate, 1 daño al Portador rival.", "Cada baja alimenta la sed del bando que sigue en pie.", isPassive: true));
        cards.Add(Card("Señor de la Grieta", Faction.Red_Ash, CardType.Unit, 6, 6, 5, Keyword.None, "Al atacar, inflige 2 daño al Portador rival si no hay Guardia.", "Si la puerta está abierta, el trono ya cayó."));
        cards.Add(Card("Veterano del Cráter", Faction.Red_Ash, CardType.Unit, 6, 6, 6, Keyword.None, "Al entrar, inflige 2 daño a una unidad rival.", "No necesita gritar para que el carril ceda."));
        cards.Add(Card("Corona de Brasas", Faction.Red_Ash, CardType.Artifact, 6, 0, 0, Keyword.None, "La unidad equipada gana +2/+2 y +1 daño al Portador al atacar.", "Quien la lleva se corona en vida y arde en el mismo acto.", isEquipment: true, bonusAtk: 2, bonusHealth: 2));
        cards.Add(Card("Trono de Hierro Negro", Faction.Red_Ash, CardType.Artifact, 6, 0, 0, Keyword.None, "Tus unidades ganan +2 ATK mientras atacan al Portador rival.", "El maná no se pide; se cobra en el rostro.", isPassive: true, bonusAtk: 2));
        cards.Add(Card("Titan del Cráter", Faction.Red_Ash, CardType.Unit, 7, 7, 7, Keyword.Guard, "Al entrar, inflige 3 daño a unidades enemigas en 1 carril.", "Cuando él pisa el carril, la grieta tiembla de verdad.", hasGuard: true));
        cards.Add(Card("Detonación de la Grieta", Faction.Red_Ash, CardType.Spell, 7, 0, 0, Keyword.None, "5 daño al Portador rival; +2 Energía al Núcleo.", "Si no podemos reinar sobre el maná, lo haremos estallar.", spellDmg: 5));

        return cards;
    }

    // ============================================================
    // 🔵 EL CÓNCLAVE ETÉREO (Blue_Ethereal) - 40 cartas
    // ============================================================
    public List<CardData> CreateBlueEtherealCards()
    {
        List<CardData> cards = new List<CardData>();

        cards.Add(Card("Escriba de Tiza", Faction.Blue_Ethereal, CardType.Unit, 1, 1, 2, Keyword.None, "Al entrar, roba 1 carta; luego descarta 1 carta.", "Anota el temblor antes de que el suelo lo admita."));
        cards.Add(Card("Mensajero de Glifo", Faction.Blue_Ethereal, CardType.Unit, 1, 1, 1, Keyword.Blast, "Al atacar, inflige 1 daño a una unidad rival.", "Una sílaba afilada basta para interrumpir un juramento.", hasBlast: true));
        cards.Add(Card("Acólito del Margen", Faction.Blue_Ethereal, CardType.Unit, 1, 1, 3, Keyword.Guard, "—", "No detiene el golpe; estrecha el espacio donde puede caer.", hasGuard: true));
        cards.Add(Card("Paréntesis de Luz", Faction.Blue_Ethereal, CardType.Spell, 1, 0, 0, Keyword.Fast, "Una unidad no puede atacar este turno.", "Entre comillas, incluso el acero pierde su urgencia.", isFast: true));
        cards.Add(Card("Cesura de Tinta", Faction.Blue_Ethereal, CardType.Spell, 1, 0, 0, Keyword.Fast, "Inflige 1 daño a una unidad; si muere por ello, roba 1.", "Donde se corta la frase, se apaga el aliento.", isFast: true, spellDmg: 1));
        cards.Add(Card("Estilete de Éter", Faction.Blue_Ethereal, CardType.Artifact, 1, 0, 0, Keyword.None, "La unidad equipada gana +1 ATK y +1 daño de hechizos.", "Traza líneas que el hierro no sabe deshacer.", isEquipment: true, bonusAtk: 1));
        cards.Add(Card("Intérprete de Ceniza", Faction.Blue_Ethereal, CardType.Unit, 2, 2, 2, Keyword.None, "Al entrar, inflige 1 daño al Portador rival.", "Traduce el rugido de la grieta en una factura."));
        cards.Add(Card("Copista de Umbral", Faction.Blue_Ethereal, CardType.Unit, 2, 1, 4, Keyword.Guard, "Al final de tu turno, 1 daño a la unidad rival enfrente.", "El carril se lee mejor cuando nadie avanza.", hasGuard: true));
        cards.Add(Card("Lector de Fractura", Faction.Blue_Ethereal, CardType.Unit, 2, 2, 2, Keyword.Blast, "Al atacar, reduce en 1 ATK a una unidad rival este turno.", "Señala la fisura y deja que su propio peso la abra.", hasBlast: true));
        cards.Add(Card("Declamador de KAI", Faction.Blue_Ethereal, CardType.Unit, 2, 2, 3, Keyword.None, "El primer hechizo que lances cada turno cuesta 1 menos (mín. 1).", "La sintaxis correcta abrevia el ritual."));
        cards.Add(Card("Analista de Carril", Faction.Blue_Ethereal, CardType.Unit, 2, 3, 2, Keyword.None, "Al atacar, mira la carta superior; puedes mandarla al fondo.", "Quien prevé el siguiente verso no teme el estribillo."));
        cards.Add(Card("Lectura Forzada", Faction.Blue_Ethereal, CardType.Spell, 2, 0, 0, Keyword.Fast, "Roba 2 cartas; inflige 2 daño a tu Portador.", "Saber cuánto falta para el cierre siempre duele.", isFast: true));
        cards.Add(Card("Prisma de Nota", Faction.Blue_Ethereal, CardType.Artifact, 2, 0, 0, Keyword.None, "+1/+2; al atacar, ignora palabras clave de la unidad defensora.", "Refracta la intención hasta dejarla muda.", isEquipment: true, bonusAtk: 1, bonusHealth: 2));
        cards.Add(Card("Glosa de Cierre", Faction.Blue_Ethereal, CardType.Artifact, 2, 0, 0, Keyword.None, "1 vez/turno, al destruir un Artefacto rival, roba 1 carta.", "Cada anotación tachada libera un margen útil.", isPassive: true));
        cards.Add(Card("Gramático del Vacío", Faction.Blue_Ethereal, CardType.Unit, 3, 2, 4, Keyword.None, "Al entrar, reduce en 2 ATK a una unidad rival este turno.", "Sin predicado, el coloso es solo volumen."));
        cards.Add(Card("Celador de la Coma", Faction.Blue_Ethereal, CardType.Unit, 3, 2, 5, Keyword.Guard, "—", "Una pausa firme vale más que cien muros.", hasGuard: true));
        cards.Add(Card("Escoliasta de Bruma", Faction.Blue_Ethereal, CardType.Unit, 3, 3, 3, Keyword.None, "Al lanzar un hechizo (1/hechizo), 1 daño a una unidad rival.", "Cada nota al margen deja una cicatriz."));
        cards.Add(Card("Recitador de Cifras", Faction.Blue_Ethereal, CardType.Unit, 3, 3, 4, Keyword.None, "Al entrar, si controlas un Artefacto, 2 daño a unidad rival.", "Contar las pérdidas es también una forma de administrarlas."));
        cards.Add(Card("Refutación Menor", Faction.Blue_Ethereal, CardType.Spell, 3, 0, 0, Keyword.Fast, "Inflige 2 daño a una unidad.", "No todo argumento merece ser respondido de frente.", isFast: true, spellDmg: 2));
        cards.Add(Card("Pulso de Lexema", Faction.Blue_Ethereal, CardType.Spell, 3, 0, 0, Keyword.None, "Inflige 3 daño a una unidad rival.", "El nombre exacto de la herida la vuelve definitiva.", spellDmg: 3));
        cards.Add(Card("Atlas del Cónclave", Faction.Blue_Ethereal, CardType.Artifact, 3, 0, 0, Keyword.None, "Al inicio de tu turno, roba 1; si tienes 7+ cartas, descarta 1.", "Todas las grietas del mundo caben en un folio.", isPassive: true));
        cards.Add(Card("Cálamo de Cristal", Faction.Blue_Ethereal, CardType.Artifact, 3, 0, 0, Keyword.None, "+2 ATK; al dañar a un Portador, roba 1 carta.", "Escribe con filo sobre piel que no olvida.", isEquipment: true, bonusAtk: 2));
        cards.Add(Card("Archivero de Grieta", Faction.Blue_Ethereal, CardType.Unit, 4, 3, 5, Keyword.None, "Al entrar, devuelve un hechizo de tu cementerio (coste ≤3).", "Nada se pierde en KAI; solo cambia de estante."));
        cards.Add(Card("Centinela del Glosario", Faction.Blue_Ethereal, CardType.Unit, 4, 3, 6, Keyword.Guard, "Al recibir daño de un ataque, 1 daño al Portador rival.", "Quien toca la definición paga el arancel.", hasGuard: true));
        cards.Add(Card("Orador de la Síntesis", Faction.Blue_Ethereal, CardType.Unit, 4, 4, 4, Keyword.None, "Tus hechizos de daño hacen +1 a unidades (no a Portadores).", "La conclusión cae con el peso de diez premisas."));
        cards.Add(Card("Inquisidor de Símbolos", Faction.Blue_Ethereal, CardType.Unit, 4, 4, 3, Keyword.None, "Al entrar, destruye un Artefacto rival (Equipo o Pasivo).", "Las herejías de hierro se corrigen con borrador."));
        cards.Add(Card("Disonancia Arcana", Faction.Blue_Ethereal, CardType.Spell, 4, 0, 0, Keyword.None, "Inflige 2 daño a todas las unidades rivales; roba 1 carta.", "Un acorde roto basta para deshacer su formación.", spellDmg: 2));
        cards.Add(Card("Redacción Final", Faction.Blue_Ethereal, CardType.Spell, 4, 0, 0, Keyword.None, "Inflige 4 daño a una unidad; si muere, 2 al Portador rival.", "El punto final no admite apelación.", spellDmg: 4));
        cards.Add(Card("Compás de Silencio", Faction.Blue_Ethereal, CardType.Artifact, 4, 0, 0, Keyword.None, "+2/+3; no puede atacar a Guardia (sí al Portador).", "Traza el perímetro y deja que el resto espere.", isEquipment: true, bonusAtk: 2, bonusHealth: 3));
        cards.Add(Card("Maestro de la Glosa", Faction.Blue_Ethereal, CardType.Unit, 5, 4, 6, Keyword.None, "1 vez/turno, al final de tu turno, 1 daño a unidad herida rival.", "El comentario siempre es más cruel que el texto."));
        cards.Add(Card("Bastión de Pergamino", Faction.Blue_Ethereal, CardType.Unit, 5, 3, 7, Keyword.Guard, "Al entrar, roba 1; +1 HP a otras unidades (no cura heridas).", "Capas de papel cosidas con hilo de tormenta.", hasGuard: true));
        cards.Add(Card("Traductor de Ruina", Faction.Blue_Ethereal, CardType.Unit, 5, 5, 4, Keyword.None, "Al entrar, 2 daño al Portador rival si lanzaste 2+ hechizos.", "Cuando la traducción es literal, el final es inevitable."));
        cards.Add(Card("Veredicto de KAI", Faction.Blue_Ethereal, CardType.Spell, 5, 0, 0, Keyword.None, "Destruye una unidad rival con 5 o más ATK.", "Demasiada fuerza sin método es solo ruido.", spellDmg: 5));
        cards.Add(Card("Observatorio de Éter", Faction.Blue_Ethereal, CardType.Artifact, 5, 0, 0, Keyword.None, "1 vez/turno, al lanzar un hechizo, 1 daño al Portador rival.", "Mirar la grieta el tiempo suficiente la vuelve dócil.", isPassive: true));
        cards.Add(Card("Arconte de Sintaxis", Faction.Blue_Ethereal, CardType.Unit, 6, 5, 5, Keyword.Blast, "Al atacar, inflige 2 daño a una unidad rival.", "Ordena el caos en una sola oración.", hasBlast: true));
        cards.Add(Card("Custodio del Cierre", Faction.Blue_Ethereal, CardType.Unit, 6, 5, 7, Keyword.Guard, "Tus unidades con Guardia no reciben daño de hechizos rivales.", "La gramática protege a quien la sostiene.", hasGuard: true));
        cards.Add(Card("Canon de Ruptura", Faction.Blue_Ethereal, CardType.Spell, 6, 0, 0, Keyword.None, "Inflige 3 daño a todas las unidades enemigas en 1 carril.", "Si el texto no convence, se reescribe el tablero.", spellDmg: 3));
        cards.Add(Card("Códice de Contención", Faction.Blue_Ethereal, CardType.Artifact, 6, 0, 0, Keyword.None, "1 vez/turno, al final de tu turno, 1 daño/carril sin unidades rivales.", "El silencio también cobra renta.", isPassive: true));
        cards.Add(Card("Soberano del Lexicón", Faction.Blue_Ethereal, CardType.Unit, 7, 6, 6, Keyword.Guard, "Al entrar, roba 1 carta y destruye una unidad rival (coste ≤3).", "Donde él pronuncia la ley, el carril se cierra.", hasGuard: true));
        cards.Add(Card("Clausura Sintáctica", Faction.Blue_Ethereal, CardType.Spell, 7, 0, 0, Keyword.None, "4 daño al Portador rival; +2 Energía al Núcleo.", "Una última coma y el mundo vuelve a ser legible.", spellDmg: 4));

        return cards;
    }

    // ============================================================
    // ⚪ LA ORDEN DEL BORDE (White_Order) - 40 cartas
    // ============================================================
    public List<CardData> CreateWhiteOrderCards()
    {
        List<CardData> cards = new List<CardData>();

        cards.Add(Card("Recluta del Dique", Faction.White_Order, CardType.Unit, 1, 1, 3, Keyword.Guard, "Sin efecto.", "El primer ladrillo de la Orden no pide gloria; pide plomo.", hasGuard: true));
        cards.Add(Card("Vigía de Vanguardia", Faction.White_Order, CardType.Unit, 1, 1, 2, Keyword.Blast, "Al atacar, antes de resolver el combate, cura 1 HP a tu Portador.", "Golpea primero para que el turno rival llegue cansado.", hasBlast: true));
        cards.Add(Card("Portero de Piedra", Faction.White_Order, CardType.Unit, 1, 2, 2, Keyword.None, "Al entrar, si controlas una unidad con Guardia, gana +1 HP permanente.", "Cierra el hueco antes de que se oiga el cuerno."));
        cards.Add(Card("Velo de Cal", Faction.White_Order, CardType.Spell, 1, 0, 0, Keyword.Fast, "Reduce en 2 el daño que recibe una unidad este turno (mín. 0).", "Blanquea el impacto y devuelve el golpe a su medida.", isFast: true));
        cards.Add(Card("Reparo Urgente", Faction.White_Order, CardType.Spell, 1, 0, 0, Keyword.Fast, "Cura 2 HP a una unidad o a tu Portador.", "Sutura la grieta en la piel antes de que alcance el hueso.", isFast: true, spellHeal: 2));
        cards.Add(Card("Brazal de Argamasa", Faction.White_Order, CardType.Artifact, 1, 0, 0, Keyword.None, "La unidad equipada gana +0/+2.", "Mezcla de cal y hierro que endurece hasta el codo.", isEquipment: true, bonusHealth: 2));
        cards.Add(Card("Escudero de la Línea", Faction.White_Order, CardType.Unit, 2, 1, 4, Keyword.Guard, "—", "No retrocede un paso; el paso retrocede ante él.", hasGuard: true));
        cards.Add(Card("Martillo del Borde", Faction.White_Order, CardType.Unit, 2, 2, 3, Keyword.Blast, "Al atacar, reduce en 1 ATK a la unidad defensora este turno.", "Desarma el ímpetu antes de que el choque termine.", hasBlast: true));
        cards.Add(Card("Custodio de Mortero", Faction.White_Order, CardType.Unit, 2, 2, 3, Keyword.None, "1 vez/turno, al final de tu turno, cura 1 HP a una unidad herida.", "Donde hay grieta, hay argamasa."));
        cards.Add(Card("Sentinela del Foso", Faction.White_Order, CardType.Unit, 2, 1, 5, Keyword.Guard, "No puede atacar al Portador rival.", "Su juramento es el umbral, no la conquista.", hasGuard: true));
        cards.Add(Card("Jurado de la Muralla", Faction.White_Order, CardType.Unit, 2, 2, 3, Keyword.None, "Mientras controles 2+ Guardias, gana +1/+1.", "En fila cerrada, el miedo no encuentra esquina."));
        cards.Add(Card("Contención Breve", Faction.White_Order, CardType.Spell, 2, 0, 0, Keyword.Fast, "Evita que una unidad rival ataque en este turno.", "Detener el avance también es una victoria.", isFast: true));
        cards.Add(Card("Consagración Menor", Faction.White_Order, CardType.Spell, 2, 0, 0, Keyword.Fast, "Cura 3 HP a tu Portador; si tienes 30 HP, roba 1 carta.", "El margen intacto es la mejor oración.", isFast: true, spellHeal: 3));
        cards.Add(Card("Grapa del Borde", Faction.White_Order, CardType.Artifact, 2, 0, 0, Keyword.None, "+1/+1; si la unidad tiene Guardia, gana +1 HP permanente adicional.", "Sujeta la armadura cuando el carril tiembla.", isEquipment: true, bonusAtk: 1, bonusHealth: 1));
        cards.Add(Card("Alférez del Bastión", Faction.White_Order, CardType.Unit, 3, 2, 5, Keyword.Guard, "Al entrar, otorga +1 HP permanente a tus unidades con Guardia.", "Marca el ángulo donde muere la carga.", hasGuard: true));
        cards.Add(Card("Cantero de Contención", Faction.White_Order, CardType.Unit, 3, 3, 4, Keyword.None, "Al entrar, destruye un Artefacto rival (Equipo o Pasivo).", "Demuele el andamiaje antes de que alcen la torre."));
        cards.Add(Card("Clérigo del Umbral", Faction.White_Order, CardType.Unit, 3, 2, 5, Keyword.None, "1 vez/turno, al final de tu turno, cura 2 HP a tu Portador.", "Cada respiro ganado es un turno más de equilibrio."));
        cards.Add(Card("Hoplita de Salitre", Faction.White_Order, CardType.Unit, 3, 3, 4, Keyword.Guard, "Tras recibir daño de ataque, cura 1 HP a una aliada (o a sí).", "La sal conserva lo que el fuego intenta borrar.", hasGuard: true));
        cards.Add(Card("Purga de Escorias", Faction.White_Order, CardType.Spell, 3, 0, 0, Keyword.None, "Inflige 2 daño a una unidad; cura 2 HP a tu Portador.", "Limpia el carril y restaura el pulso.", spellDmg: 2, spellHeal: 2));
        cards.Add(Card("Voto de Estabilidad", Faction.White_Order, CardType.Spell, 3, 0, 0, Keyword.None, "Tus unidades con Guardia ganan +0/+2 este turno.", "Nadie cae mientras el Borde respire."));
        cards.Add(Card("Pilastra de Marfil", Faction.White_Order, CardType.Artifact, 3, 0, 0, Keyword.None, "1 vez/turno, al curar a tu Portador, roba 1 carta tras curar.", "La paciencia bien cimentada siempre rinde.", isPassive: true));
        cards.Add(Card("Pavesa de Hierro Blanco", Faction.White_Order, CardType.Artifact, 3, 0, 0, Keyword.None, "+1/+3; al atacar, gana Guardia este turno.", "Avanza cubriendo el flanco que nadie más protege.", isEquipment: true, bonusAtk: 1, bonusHealth: 3));
        cards.Add(Card("Guardián de la Presa", Faction.White_Order, CardType.Unit, 4, 3, 6, Keyword.Guard, "Al entrar, reduce en 1 el daño de ataques dirigidos a unidades en su carril este turno.", "Represa la marea antes de que inunde el patio.", hasGuard: true));
        cards.Add(Card("Preceptora del Borde", Faction.White_Order, CardType.Unit, 4, 3, 5, Keyword.None, "1 vez/turno, al final de tu turno, cura 1 HP a tus unidades dañadas.", "La disciplina sana más rápido que la tregua."));
        cards.Add(Card("Martillador de Cimientos", Faction.White_Order, CardType.Unit, 4, 4, 5, Keyword.None, "Al entrar, inflige 2 daño a una unidad rival y luego destruye su Equipo equipado.", "Donde el hierro estorba, se devuelve a la fundición."));
        cards.Add(Card("Baluarte de Ceniza Blanca", Faction.White_Order, CardType.Unit, 4, 2, 6, Keyword.Guard, "Automático (1/partida): si recibe daño letal, evita ese daño y queda a 1 HP.", "Aun partida en dos, la muralla sigue en pie.", hasGuard: true));
        cards.Add(Card("Tregua de Acero", Faction.White_Order, CardType.Spell, 4, 0, 0, Keyword.None, "Cura 4 HP a tu Portador y 2 HP a una unidad.", "No es paz: es reorganizar la guardia.", spellHeal: 4));
        cards.Add(Card("Demoler el Cerco", Faction.White_Order, CardType.Spell, 4, 0, 0, Keyword.None, "Destruye un Artefacto rival; si es Pasivo, roba 1 carta.", "Si el rival construye un altar, lo derribamos."));
        cards.Add(Card("Coraza del Sostenido", Faction.White_Order, CardType.Artifact, 4, 0, 0, Keyword.None, "+2/+3; reduce en 1 el daño recibido por la unidad (mín. 1).", "Hecha para durar más que la cólera del atacante.", isEquipment: true, bonusAtk: 2, bonusHealth: 3));
        cards.Add(Card("Heraldo del Dique", Faction.White_Order, CardType.Unit, 5, 4, 6, Keyword.Blast, "Al atacar, gana Guardia este turno.", "Donde él golpea, se levanta una trinchera.", hasBlast: true));
        cards.Add(Card("Torreón Viviente", Faction.White_Order, CardType.Unit, 5, 3, 7, Keyword.None, "Al entrar, roba 1 carta si controlas 2+ unidades con Guardia.", "Piedra viva que no conoce el retroceso."));
        cards.Add(Card("Árbitro de la Grieta", Faction.White_Order, CardType.Unit, 5, 4, 6, Keyword.None, "Al final de tu turno, si tienes 5+ HP más que el rival, inflige 1 daño al Portador rival.", "El equilibrio también tiene filo."));
        cards.Add(Card("Sentencia del Borde", Faction.White_Order, CardType.Spell, 5, 0, 0, Keyword.None, "Destruye una unidad rival con 4+ ATK.", "La desmesura siempre termina chocando con el muro."));
        cards.Add(Card("Reloj de Caliza", Faction.White_Order, CardType.Artifact, 5, 0, 0, Keyword.None, "1 vez/turno, al final de tu turno, cura 2 HP a tu Portador.", "El tiempo favorece a quien no tiene prisa por morir.", isPassive: true));
        cards.Add(Card("Soberano de la Muralla", Faction.White_Order, CardType.Unit, 6, 5, 7, Keyword.Guard, "Tus otras unidades con Guardia ganan +0/+1.", "Mientras él sostenga el estandarte, el carril no cae.", hasGuard: true));
        cards.Add(Card("Custodio del Horizonte", Faction.White_Order, CardType.Unit, 6, 5, 7, Keyword.None, "Al entrar, cura 3 HP a tu Portador.", "El último bastión antes del silencio."));
        cards.Add(Card("Baluarte de Silencio", Faction.White_Order, CardType.Artifact, 6, 0, 0, Keyword.None, "Guardias reciben -1 daño de hechizos rivales (mín. 1).", "La piedra amortigua incluso la palabra más afilada.", isPassive: true));
        cards.Add(Card("Corona de Piedra Viva", Faction.White_Order, CardType.Artifact, 6, 0, 0, Keyword.None, "+2/+3; 1 vez/turno, al final de tu turno, puedes curar 1 HP a la unidad equipada.", "Quien corona el Borde no teme el desgaste.", isEquipment: true, bonusAtk: 2, bonusHealth: 3));
        cards.Add(Card("Coloso del Borde", Faction.White_Order, CardType.Unit, 7, 6, 7, Keyword.None, "Al entrar, destruye unidad rival (coste ≤3); cura 2 HP Portador.", "No viene a conquistar; viene a que nadie más pase."));
        cards.Add(Card("Sello de Contención", Faction.White_Order, CardType.Spell, 7, 0, 0, Keyword.None, "Cura 3 HP a Portador; +2 Energía al Núcleo.", "Sellamos el flujo antes de que devore lo que queda.", spellHeal: 3));

        return cards;
    }

    // ============================================================
    // 🟢 LOS TEJEDORES DEL FLUJO (Green_Weavers) - 40 cartas
    // ============================================================
    public List<CardData> CreateGreenWeaversCards()
    {
        List<CardData> cards = new List<CardData>();

        cards.Add(Card("Aprendiz de Bobina", Faction.Green_Weavers, CardType.Unit, 1, 1, 2, Keyword.None, "Al entrar, si controlas un Artefacto, gana +1 ATK este turno.", "Enhebra el cobre antes de que el taller se enfríe."));
        cards.Add(Card("Mensajero de Bobina", Faction.Green_Weavers, CardType.Unit, 1, 1, 2, Keyword.Blast, "Al atacar, gana +1 ATK este turno si tienes 5+ maná máx.", "Entrega el pulso antes de que el rival acomode la guardia.", hasBlast: true));
        cards.Add(Card("Vigía de Borne", Faction.Green_Weavers, CardType.Unit, 1, 1, 3, Keyword.Guard, "—", "Aísla el carril para que el transformador no salte.", hasGuard: true));
        cards.Add(Card("Derivación Rápida", Faction.Green_Weavers, CardType.Spell, 1, 0, 0, Keyword.Fast, "Gana 1 maná este turno (no excede el máximo de 10).", "Un desvío limpio vale más que un turno entero.", isFast: true));
        cards.Add(Card("Cortocircuito", Faction.Green_Weavers, CardType.Spell, 1, 0, 0, Keyword.Fast, "Inflige 1 daño a una unidad; si está equipada, +1 daño a ella.", "Donde sobra el cable, el hierro se quema solo.", isFast: true, spellDmg: 1));
        cards.Add(Card("Pinza de Cobre", Faction.Green_Weavers, CardType.Artifact, 1, 0, 0, Keyword.None, "La unidad equipada gana +1/+1.", "Muerde el borde y no suelta hasta que cede el carril.", isEquipment: true, bonusAtk: 1, bonusHealth: 1));
        cards.Add(Card("Remachador de Flujo", Faction.Green_Weavers, CardType.Unit, 2, 2, 2, Keyword.None, "Al entrar, gana 1 maná este turno (no excede el máximo de 10).", "Remacha el ritmo antes de que el rival lea el tablero."));
        cards.Add(Card("Soldador de Carril", Faction.Green_Weavers, CardType.Unit, 2, 2, 3, Keyword.Blast, "Al atacar, gana +1 ATK este turno si controlas un Artefacto Equipo.", "Sella la junta mientras el choque aún está caliente.", hasBlast: true));
        cards.Add(Card("Guardián de Enlace", Faction.Green_Weavers, CardType.Unit, 2, 1, 4, Keyword.Guard, "Al entrar, si controlas un Artefacto Pasivo, gana +1 HP permanente.", "Sostiene el cableado sin pedir permiso al abismo.", hasGuard: true));
        cards.Add(Card("Tejedor de Hilos", Faction.Green_Weavers, CardType.Unit, 2, 2, 3, Keyword.None, "1 vez/turno, al equipar un Artefacto a una unidad que controles, roba 1 carta.", "Cada empalme bien medido abre una lectura nueva."));
        cards.Add(Card("Calibrador de Pulso", Faction.Green_Weavers, CardType.Unit, 2, 3, 2, Keyword.None, "Al atacar, reduce en 1 el coste de tu próximo Artefacto este turno.", "Ajusta la toma mientras el rival calcula el impacto."));
        cards.Add(Card("Puente de Tensión", Faction.Green_Weavers, CardType.Spell, 2, 0, 0, Keyword.Fast, "Mueve un Equipo propio a otra unidad aliada; gana +1 ATK este turno.", "El hierro cambia de mano; la descarga no se detiene.", isFast: true));
        cards.Add(Card("Empalme de Reserva", Faction.Green_Weavers, CardType.Spell, 2, 0, 0, Keyword.Fast, "Sube tu maná máximo en 1 (máx. 10); inflige 1 daño a tu Portador.", "Abrir una toma nueva siempre cobra en la propia piel.", isFast: true));
        cards.Add(Card("Condensador Portátil", Faction.Green_Weavers, CardType.Artifact, 2, 0, 0, Keyword.None, "+1/+2; al final de tu turno, si la unidad equipada no atacó, gana 1 maná este turno.", "Acumula sobrantes para el disparo que nadie espera.", isEquipment: true, bonusAtk: 1, bonusHealth: 2));
        cards.Add(Card("Ingeniero de Red", Faction.Green_Weavers, CardType.Unit, 3, 2, 4, Keyword.None, "Al entrar, destruye un Artefacto rival (Equipo o Pasivo).", "Desarma el taller ajeno antes de tender el propio."));
        cards.Add(Card("Bastión de Bobinado", Faction.Green_Weavers, CardType.Unit, 3, 2, 5, Keyword.Guard, "—", "Su armadura zumba con el mismo pulso que la grieta.", hasGuard: true));
        cards.Add(Card("Trazador de Circuito", Faction.Green_Weavers, CardType.Unit, 3, 3, 3, Keyword.None, "Al final de tu turno, si controlas 2+ Artefactos, 1 daño al Portador.", "Cada nodo conectado deja un eco en el trono rival."));
        cards.Add(Card("Recolector de Chispa", Faction.Green_Weavers, CardType.Unit, 3, 3, 4, Keyword.None, "Al entrar, si tienes 6+ maná máx., 2 daño a una unidad rival.", "Cuando sobra voltaje, hasta el sobrante muerde."));
        cards.Add(Card("Sobrecarga de Línea", Faction.Green_Weavers, CardType.Spell, 3, 0, 0, Keyword.None, "2 daño a unidad rival; +1 daño por cada Equipo equipado en ella.", "Exige demasiado al circuito y deja que reviente.", spellDmg: 2));
        cards.Add(Card("Tender Tendido", Faction.Green_Weavers, CardType.Spell, 3, 0, 0, Keyword.None, "Sube tu maná máximo en 1 (máx. 10) y roba 1 carta.", "Más alcance, más margen, menos excusas."));
        cards.Add(Card("Bus de Contención", Faction.Green_Weavers, CardType.Artifact, 3, 0, 0, Keyword.None, "1 vez/turno, al jugar un Artefacto, +1 maná este turno (máx. 10).", "La red responde antes de que termine el acople.", isPassive: true));
        cards.Add(Card("Exoesqueleto de Latón", Faction.Green_Weavers, CardType.Artifact, 3, 0, 0, Keyword.None, "+2/+2; tras recibir daño de ataque, 1 daño al atacante (si vive).", "Coraza articulada que devuelve el golpe con interés.", isEquipment: true, bonusAtk: 2, bonusHealth: 2));
        cards.Add(Card("Maestro de Compuertas", Faction.Green_Weavers, CardType.Unit, 4, 3, 5, Keyword.None, "Al entrar, sube tu maná máximo en 1 (máx. 10).", "Abre una compuerta más y deja que el caudal decida."));
        cards.Add(Card("Centinela de Turbina", Faction.Green_Weavers, CardType.Unit, 4, 3, 6, Keyword.Guard, "Al recibir daño de ataque, reduce en 1 el daño de ese ataque (mín. 1).", "La turbina gira más rápido cuando el aire pesa.", hasGuard: true));
        cards.Add(Card("Cortador de Enlaces", Faction.Green_Weavers, CardType.Unit, 4, 4, 4, Keyword.None, "Al entrar, inflige 2 daño a una unidad rival y luego destruye el Equipo que tenga equipado.", "Cortar el suministro vale más que ganar el duelo."));
        cards.Add(Card("Forjador de Matrices", Faction.Green_Weavers, CardType.Unit, 4, 4, 4, Keyword.None, "Tus Artefactos — Equipo cuestan 1 menos (mín. 1).", "Estandariza el filo para que toda la línea responda."));
        cards.Add(Card("Descarga Colectiva", Faction.Green_Weavers, CardType.Spell, 4, 0, 0, Keyword.None, "Si controlas 2+ Artefactos, elige un carril: inflige 2 daño a todas las unidades enemigas en ese carril.", "Un solo pulso compartido basta para borrar la fila.", spellDmg: 2));
        cards.Add(Card("Reconfigurar Red", Faction.Green_Weavers, CardType.Spell, 4, 0, 0, Keyword.None, "Destruye un Artefacto rival; si era Pasivo, roba 1 carta inmediatamente.", "Si no podemos enchufarnos a su torre, la desmontamos."));
        cards.Add(Card("Arnés de Inducción", Faction.Green_Weavers, CardType.Artifact, 4, 0, 0, Keyword.None, "+2/+2; al atacar, gana +1 ATK por cada Artefacto Equipo que controles (máx. +2).", "Cada enlace suma empuje antes de que choque el metal.", isEquipment: true, bonusAtk: 2, bonusHealth: 2));
        cards.Add(Card("Conductor de Descarga", Faction.Green_Weavers, CardType.Unit, 5, 4, 5, Keyword.Blast, "Al atacar, inflige 1 daño a la unidad defensora (ignora Guardia).", "Llega antes que la orden y descarga sobre el hueco.", hasBlast: true));
        cards.Add(Card("Pilón de Estabilización", Faction.Green_Weavers, CardType.Unit, 5, 3, 7, Keyword.Guard, "Al entrar, si tienes 8+ maná máx., roba 1 carta; puedes curar 2 HP a tu Portador.", "Ancla el flujo cuando la grieta empieza a temblar.", hasGuard: true));
        cards.Add(Card("Arquitecto del Voltio", Faction.Green_Weavers, CardType.Unit, 5, 4, 6, Keyword.None, "1 vez/turno, al final de tu turno, inflige 1 daño al Portador rival si controlas 3+ Artefactos.", "El cálculo es simple: más nodos, menos resistencia."));
        cards.Add(Card("Pulso de Ruptura", Faction.Green_Weavers, CardType.Spell, 5, 0, 0, Keyword.None, "Destruye una unidad rival con 5+ ATK; si tienes 8+ maná máx., roba 1 carta inmediatamente.", "Desconecta lo que no puede sostenerse."));
        cards.Add(Card("Matriz de Flujo Vivo", Faction.Green_Weavers, CardType.Artifact, 5, 0, 0, Keyword.None, "1 vez/turno, al inicio, +1 maná máx. (máx. 10) antes de reponer.", "El taller crece por sí solo mientras nadie lo apague.", isPassive: true));
        cards.Add(Card("Titan de Bobinado", Faction.Green_Weavers, CardType.Unit, 6, 5, 6, Keyword.Guard, "Al entrar, gana +1/+1 permanente por cada Artefacto que controles (máx. +2/+2).", "No es un coloso de carne; es una central con piernas.", hasGuard: true));
        cards.Add(Card("Soberano del Circuito", Faction.Green_Weavers, CardType.Unit, 6, 5, 6, Keyword.None, "Tus unidades equipadas no reciben daño de hechizos rivales (mín. 1).", "Quien gobierna la red decide qué golpes pasan."));
        cards.Add(Card("Subestación de KAI", Faction.Green_Weavers, CardType.Artifact, 6, 0, 0, Keyword.None, "1 vez/turno, al final de tu turno, gana 1 maná en tu próximo turno.", "Guarda el excedente para el golpe definitivo.", isPassive: true));
        cards.Add(Card("Corona de Conductores", Faction.Green_Weavers, CardType.Artifact, 6, 0, 0, Keyword.None, "+2/+2; 1 vez/turno, tras destruir una unidad rival, gana 1 maná este turno.", "Cada baja alimenta el siguiente salto de tensión.", isEquipment: true, bonusAtk: 2, bonusHealth: 2));
        cards.Add(Card("Coloso de la Red", Faction.Green_Weavers, CardType.Unit, 7, 6, 6, Keyword.Guard, "Al entrar, destruye 1 Artefacto rival; tus unidades equipadas ganan +1 ATK este turno.", "Donde pisa, el tablero entero se vuelve su circuito.", hasGuard: true));
        cards.Add(Card("Derivación del Núcleo", Faction.Green_Weavers, CardType.Spell, 7, 0, 0, Keyword.None, "3 daño al Portador; +2 Energía al Núcleo.", "Conectamos el último cable al centro; que decida el marcador.", spellDmg: 3));

        return cards;
    }

    // ============================================================
    // Helper
    // ============================================================
    private CardData Card(string name, Faction faction, CardType type, int cost, int atk, int hp, Keyword keyword,
        string effect, string flavor, bool hasGuard = false, bool hasBlast = false, bool isFast = false,
        bool isEquipment = false, bool isPassive = false, int bonusAtk = 0, int bonusHealth = 0,
        bool preventsDefend = false, int spellDmg = 0, int spellBuffAtk = 0, int spellHeal = 0)
    {
        CardData c = ScriptableObject.CreateInstance<CardData>();
        c.cardName = name;
        c.faction = faction;
        c.cardType = type;
        c.manaCost = cost;
        c.attack = atk;
        c.health = hp;
        c.keyword = keyword;
        c.effectDescription = effect;
        c.flavorText = flavor;
        c.hasGuard = hasGuard;
        c.hasBlast = hasBlast;
        c.isFast = isFast;
        c.isEquipment = isEquipment;
        c.isPassive = isPassive;
        c.bonusAtk = bonusAtk;
        c.bonusHealth = bonusHealth;
        c.preventsDefend = preventsDefend;
        c.isSpellDamage = spellDmg > 0;
        c.spellDamage = spellDmg;
        c.isSpellBuff = spellBuffAtk > 0;
        c.spellBuffAtk = spellBuffAtk;
        c.isSpellHeal = spellHeal > 0;
        c.spellHeal = spellHeal;
        return c;
    }
}