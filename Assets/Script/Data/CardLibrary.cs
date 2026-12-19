using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardLibrary", menuName = "KAI/Card Library")]
public class CardLibrary : ScriptableObject
{
    public List<CardData> allCards = new List<CardData>();

    public List<CardData> GetRandomDeckOfFaction(Faction faction, int size)
    {
        List<CardData> factionCards = allCards.FindAll(c => c.faction == faction || c.faction == Faction.None);
        List<CardData> deck = new List<CardData>();
        while (deck.Count < size && factionCards.Count > 0)
            deck.Add(factionCards[Random.Range(0, factionCards.Count)]);
        return deck;
    }

    // --- NUEVO: Genera las 40 cartas de Red_Ash ---
    public List<CardData> CreateRedAshCards()
    {
        List<CardData> cards = new List<CardData>();

        // 1
        cards.Add(Card("Recluta de Escoria", CardType.Unit, 1, 2, 1, Keyword.None,
            "Sin efecto.", "En la ceniza no hay reclutas; solo quien aguanta el primer corte."));
        // 2
        cards.Add(Card("Corredor de Brasas", CardType.Unit, 1, 1, 2, Keyword.Blast,
            "Gana +1 ATK este turno si el Portador rival recibió daño.", "Cruza el carril antes de que el humo decida quién vive.", hasBlast: true));
        // 3
        cards.Add(Card("Vigía de Tizón", CardType.Unit, 1, 1, 3, Keyword.Guard,
            "—", "No protege la ciudad; protege el ángulo de tu espada.", hasGuard: true));
        // 4
        cards.Add(Card("Corte Seco", CardType.Spell, 1, 0, 0, Keyword.Fast,
            "Inflige 2 daño a una unidad herida (menos HP que su máximo).", "Donde ya sangra la armadura, el acero no duda.", isFast: true, spellDmg: 2));
        // 5
        cards.Add(Card("Tajo de Desafío", CardType.Spell, 1, 0, 0, Keyword.Fast,
            "Inflige 1 daño a una unidad o al Portador rival.", "Un corte rápido basta para marcar el territorio.", isFast: true, spellDmg: 1));
        // 6
        cards.Add(Card("Faja de Cenicero", CardType.Artifact, 1, 0, 0, Keyword.None,
            "La unidad equipada gana +1 ATK.", "Cuero curtido en hoguera; no resbala ni con sudor.", isEquipment: true, bonusAtk: 1));
        // 7
        cards.Add(Card("Duelista de Carbón", CardType.Unit, 2, 3, 2, Keyword.None,
            "Al atacar a una unidad, gana +1 ATK hasta el fin del turno.", "El duelo no empieza al chocar; empieza al mirar el hueco."));
        // 8
        cards.Add(Card("Azote de Llanura", CardType.Unit, 2, 2, 3, Keyword.None,
            "Al destruir una unidad rival, inflige 1 daño al Portador rival.", "Cada cadáver en el carril es un aviso para el trono."));
        // 9
        cards.Add(Card("Escudero del Cráter", CardType.Unit, 2, 2, 4, Keyword.Guard,
            "—", "Clava el hierro en la grieta y deja que el mundo se estrelle.", hasGuard: true));
        // 10
        cards.Add(Card("Hostigador de Pavesa", CardType.Unit, 2, 2, 2, Keyword.Blast,
            "—", "Entra, rasga el ritmo del rival y desaparece en el polvo.", hasBlast: true));
        // 11
        cards.Add(Card("Juramentado sin Nombre", CardType.Unit, 2, 2, 2, Keyword.None,
            "Si controlas otra unidad Hijo de la Ceniza además de esta, +1/+1.", "Nadie recuerda su apellido; todos recuerdan su fila."));
        // 12
        cards.Add(Card("Marca de Sangre", CardType.Spell, 2, 0, 0, Keyword.None,
            "Una unidad gana +2 ATK este turno; si no ha atacado, ataca ya.", "No es una orden: es una deuda cobrada en voz alta.", spellBuffAtk: 2));
        // 13
        cards.Add(Card("Chispa de Reto", CardType.Spell, 2, 0, 0, Keyword.Fast,
            "Inflige 2 daño a una unidad; si muere por ello, roba 1 carta.", "Responde al turno rival con el mismo idioma: hierro.", isFast: true, spellDmg: 2));
        // 14
        cards.Add(Card("Grillete de Escoria", CardType.Artifact, 2, 0, 0, Keyword.None,
            "La unidad equipada gana +2 ATK y -1 HP.", "Te ata al combate; te impide retroceder.", isEquipment: true, bonusAtk: 2, bonusHealth: -1));
        // 15
        cards.Add(Card("Segador de Ceniza", CardType.Unit, 3, 4, 3, Keyword.None,
            "Al entrar, inflige 1 daño a todas las unidades dañadas.", "Donde el fuego ya pasó, la cosecha es inmediata."));
        // 16
        cards.Add(Card("Rompefilas de Hierro", CardType.Unit, 3, 3, 4, Keyword.None,
            "Sus ataques ignoran Guardia si el rival controla 2+ unidades.", "Si cierran el paso, abrimos otro carril con el pecho."));
        // 17
        cards.Add(Card("Bastión de Escoria", CardType.Unit, 3, 2, 5, Keyword.Guard,
            "Al recibir daño de un ataque, inflige 1 daño al atacante.", "Un muro que devuelve el golpe enseña mejores modales.", hasGuard: true));
        // 18
        cards.Add(Card("Esquirla de Duelo", CardType.Unit, 3, 4, 3, Keyword.None,
            "Al entrar, inflige 1 daño a tu Portador y destruye 1 Artefacto rival.", "Rompes su hierro pagando el peaje con tu propia sangre."));
        // 19
        cards.Add(Card("Furia de Pira", CardType.Spell, 3, 0, 0, Keyword.None,
            "Todas tus unidades ganan +1 ATK este turno.", "Cuando el humo sube, nadie calcula el retorno.", spellBuffAtk: 1));
        // 20
        cards.Add(Card("Rompeforjas", CardType.Spell, 3, 0, 0, Keyword.None,
            "Destruye un Artefacto rival; si era Equipo, inflige 2 daño a su unidad.", "Sin filigrana ni acero prestado, solo queda el hueso.", spellDmg: 2));
        // 21
        cards.Add(Card("Yunque de Sangre", CardType.Artifact, 3, 0, 0, Keyword.None,
            "Tus unidades equipadas ganan +1 HP (no cura heridas previas).", "Forjado donde el metal se enfría con vapor de huesos.", isPassive: true, bonusHealth: 1));
        // 22
        cards.Add(Card("Hoja del Desterrado", CardType.Artifact, 3, 0, 0, Keyword.None,
            "La unidad equipada gana +3 ATK y no puede defender.", "No sirve para guardar la espalda; solo para quitar la cabeza.", isEquipment: true, bonusAtk: 3, preventsDefend: true));
        // 23
        cards.Add(Card("Verdugo de la Herida", CardType.Unit, 4, 5, 4, Keyword.None,
            "Al entrar, inflige 2 daño a una unidad rival ya dañada.", "Rematar no es crueldad; es terminar el rito."));
        // 24
        cards.Add(Card("Campeón de Brasas", CardType.Unit, 4, 4, 5, Keyword.None,
            "Al final de tu turno, inflige 2 daño al Portador rival.", "Mientras respire en el tablero, el reloj corre en tu contra."));
        // 25
        cards.Add(Card("Muralla de Tizón", CardType.Unit, 4, 3, 6, Keyword.Guard,
            "—", "La Orden lo llama contención; nosotros, trinchera.", hasGuard: true));
        // 26
        cards.Add(Card("Jinete de la Pavesa", CardType.Unit, 4, 4, 3, Keyword.Blast,
            "Al atacar, inflige 1 daño a unidades adyacentes del rival.", "El galope parte la línea antes de que el choque cierre.", hasBlast: true));
        // 27
        cards.Add(Card("Duelo a Muerte", CardType.Spell, 4, 0, 0, Keyword.None,
            "Dos unidades (tuya y rival) se infligen su ATK; ignora Guardia.", "Sin jueces, sin tregua, sin testigos que sobrevivan.", spellDmg: 1));
        // 28
        cards.Add(Card("Lluvia de Cinders", CardType.Spell, 4, 0, 0, Keyword.None,
            "Inflige 2 daño a cada unidad enemiga.", "Si todos arden, el carril deja de importar.", spellDmg: 2));
        // 29
        cards.Add(Card("Cinturón del Conquistador", CardType.Artifact, 4, 0, 0, Keyword.None,
            "La unidad equipada gana +2/+2; al matar, roba 1 carta.", "Quien toma el trofeo, toma también el siguiente duelo.", isEquipment: true, bonusAtk: 2, bonusHealth: 2));
        // 30
        cards.Add(Card("Caudillo de Ceniza", CardType.Unit, 5, 6, 5, Keyword.None,
            "Tus otras unidades ganan +1 ATK mientras esté en juego.", "No pide lealtad; exige que no mires atrás."));
        // 31
        cards.Add(Card("Coloso de Escoria", CardType.Unit, 5, 5, 7, Keyword.Guard,
            "Al entrar, destruye un Artefacto (Equipo o Pasivo) rival.", "Aplasta la filigrana y deja solo la carne.", hasGuard: true));
        // 32
        cards.Add(Card("Ejecutor del Abismo", CardType.Unit, 5, 6, 4, Keyword.None,
            "Si el Portador rival tiene 10 o menos HP, gana +2 ATK.", "El olor a derrota acelera su paso."));
        // 33
        cards.Add(Card("Llamarada de Honor", CardType.Spell, 5, 0, 0, Keyword.None,
            "Inflige 4 daño a una unidad y 2 al Portador rival.", "Una descarga limpia para quien no quiso arrodillarse.", spellDmg: 4));
        // 34
        cards.Add(Card("Altar de la Herida Abierta", CardType.Artifact, 5, 0, 0, Keyword.None,
            "1 vez/turno, al morir una unidad en combate, 1 daño al Portador rival.", "Cada baja alimenta la sed del bando que sigue en pie.", isPassive: true));
        // 35
        cards.Add(Card("Señor de la Grieta", CardType.Unit, 6, 6, 5, Keyword.None,
            "Al atacar, inflige 2 daño al Portador rival si no hay Guardia.", "Si la puerta está abierta, el trono ya cayó."));
        // 36
        cards.Add(Card("Veterano del Cráter", CardType.Unit, 6, 6, 6, Keyword.None,
            "Al entrar, inflige 2 daño a una unidad rival.", "No necesita gritar para que el carril ceda."));
        // 37
        cards.Add(Card("Corona de Brasas", CardType.Artifact, 6, 0, 0, Keyword.None,
            "La unidad equipada gana +2/+2 y +1 daño al Portador al atacar.", "Quien la lleva se corona en vida y arde en el mismo acto.", isEquipment: true, bonusAtk: 2, bonusHealth: 2));
        // 38
        cards.Add(Card("Trono de Hierro Negro", CardType.Artifact, 6, 0, 0, Keyword.None,
            "Tus unidades ganan +2 ATK mientras atacan al Portador rival.", "El maná no se pide; se cobra en el rostro.", isPassive: true, bonusAtk: 2));
        // 39
        cards.Add(Card("Titan del Cráter", CardType.Unit, 7, 7, 7, Keyword.Guard,
            "Al entrar, inflige 3 daño a unidades enemigas en 1 carril.", "Cuando él pisa el carril, la grieta tiembla de verdad.", hasGuard: true));
        // 40
        cards.Add(Card("Detonación de la Grieta", CardType.Spell, 7, 0, 0, Keyword.None,
            "5 daño al Portador rival; +2 Energía al Núcleo.", "Si no podemos reinar sobre el maná, lo haremos estallar.", spellDmg: 5));

        return cards;
    }

    private CardData Card(string name, CardType type, int cost, int atk, int hp, Keyword keyword,
        string effect, string flavor, bool hasGuard = false, bool hasBlast = false, bool isFast = false,
        bool isEquipment = false, bool isPassive = false, int bonusAtk = 0, int bonusHealth = 0,
        bool preventsDefend = false, int spellDmg = 0, int spellBuffAtk = 0, int spellHeal = 0)
    {
        CardData c = ScriptableObject.CreateInstance<CardData>();
        c.cardName = name;
        c.faction = Faction.Red_Ash;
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