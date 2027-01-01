# Guía de uso

[Docs](index.md) · [English](user-guide.md)

Pokémon Platino accesible te deja jugar a Pokémon Platino sin ver la
pantalla: lo que el juego muestra se oye con tu lector de pantalla, y unas
teclas propias te ayudan a moverte por el mapa. Oyes lo mismo que vería una
persona que ve la pantalla, sin trucos ni información oculta.

El proyecto está en desarrollo. Ya se puede jugar buena parte del juego,
pero hay pantallas que todavía no se oyen; están en
[Lo que todavía no se oye](#lo-que-todavía-no-se-oye).

## Qué necesitas

- **Windows 10 u 11.**
- **Un lector de pantalla**: NVDA (mejor la versión 2026.3 o posterior),
  JAWS u otro. Si no tienes ninguno abierto, habla la voz de Windows.
- **Tu propia copia de Pokémon Platino en español**, en un fichero `.nds`.
  El proyecto no la da ni la modifica: tienes que tener una copia legal.
  Por ahora solo funciona la versión española del juego.
- **BizHawk 2.11.1**, el emulador. Tiene que ser exactamente esa versión.
- **Un teclado.**

## Instalarlo

1. Descarga el último `AccessiblePlatinum-<versión>.zip` de la página de
   [versiones del proyecto](https://github.com/MiguelCoello37/pokemon-platino-accesible/releases).
2. Antes de descomprimirlo, desbloquéalo: selecciona el zip en el
   Explorador, pulsa Alt+Intro para abrir sus propiedades, marca la casilla
   «Desbloquear» y acepta. Si no lo haces, Windows puede impedir que
   BizHawk cargue la herramienta.
3. Descomprímelo donde quieras, por ejemplo en Documentos. Queda una carpeta
   `AccessiblePlatinum` con el lanzador (`AccessiblePlatinum.Launcher.exe`),
   una carpeta `Tool` y una carpeta `BizHawk` vacía.
4. Descarga `BizHawk-2.11.1-win-x64.zip` de la
   [página de BizHawk 2.11.1](https://github.com/TASEmulators/BizHawk/releases/tag/2.11.1),
   desbloquéalo igual que el otro y descomprime su contenido dentro de la
   carpeta `BizHawk`. Comprueba que el fichero
   `AccessiblePlatinum\BizHawk\EmuHawk.exe` existe: si queda dentro de otra
   carpeta más (`BizHawk\BizHawk-2.11.1\EmuHawk.exe`), saca su contenido un
   nivel hacia arriba.
5. Si BizHawk no llega a abrirse, instala los requisitos que pide en su
   página (el instalador de prerrequisitos de BizHawk) y vuelve a probar.

## Jugar

1. Abre `AccessiblePlatinum.Launcher.exe`. La primera vez Windows puede
   avisar de que el programa no es conocido: elige «Más información» y
   luego «Ejecutar de todas formas».
2. El lanzador te pide la ROM en un cuadro de abrir fichero: elige tu
   fichero `.nds`. Te la pide cada vez que lo abres.
3. BizHawk se abre con el juego y oyes «Listo. Platino, español». La
   ventana del juego queda delante y ya puedes jugar.

El lanzador te avisa si falta BizHawk, si su versión no es la 2.11.1 o si
no eliges ninguna ROM. Si BizHawk está abierto cuando la herramienta ha
cambiado, te pide que lo cierres.

Cada vez que lo abres, el lanzador pone el sonido del juego a la mitad, para
que no tape la voz. Tu partida se guarda dentro de
`AccessiblePlatinum\BizHawk\NDS\SaveRAM`: copia esa carpeta de vez en
cuando para no perderla.

## Las teclas del juego

Son las de BizHawk tal como viene:

| Tecla | Botón de la consola |
|---|---|
| Flechas | La cruceta |
| X | A (aceptar, hablar, pasar el texto) |
| Z | B (volver, cancelar) |
| S | X (abre el menú) |

Las demás teclas se ven y se cambian en BizHawk, en el menú *Config >
Controllers*. BizHawk también guarda el momento exacto del juego en diez
huecos: Mayúsculas+F1 a Mayúsculas+F10 guardan y F1 a F10 vuelven a él.

## Las teclas del proyecto

Funcionan con la ventana del juego delante.

| Tecla | Qué hace |
|---|---|
| T | Repite lo que hay en pantalla: el texto, o la pregunta y la opción elegida. En una tienda, la descripción del objeto. |
| C | Toca la pantalla táctil donde el juego lo pide, como la Poké Ball del profesor Rowan. Si no hay nada que tocar, dice «Nada que tocar». |
| L, J | Recorren lo que hay en el mapa: L lo siguiente, más lejos; J lo anterior. Cada cosa se dice con los pasos hasta ella. |
| K | Repite lo elegido con J y L, con los pasos desde donde estás ahora. |
| Mayúsculas+L, Mayúsculas+J | Cambian lo que recorren J y L: todo, conexiones, lugares, personas, objetos, obstáculos, para interactuar… |
| Mayúsculas+K | Dice qué estás recorriendo. |
| G | Dice el camino, giro a giro, hasta lo elegido con J y L; donde salta un bordillo dice «salta abajo» (o a la izquierda, a la derecha, arriba) como un tramo aparte. Haciendo surf, el camino va por el agua, y donde sales a tierra dice «a tierra arriba» (o a la izquierda, a la derecha, abajo), también como un tramo aparte; una cascada es una pared. En la bici, el camino solo va por donde la bici puede pasar. Desde tierra, si puedes usar Surf (la medalla, un Pokémon que lo sepa y nadie que te acompañe), el camino también puede entrar en el agua cuando así es más corto, y ahí dice «surfea arriba» (o a la izquierda, a la derecha, abajo). Si un Pokémon de tu equipo sabe Corte o Golpe Roca y tienes la medalla que pide (la Bosque o la Lignito), el camino también puede atravesar un árbol o una roca, que cuenta como un paso, cuando así es más corto, y ahí dice «corta el árbol» o «rompe la roca», con «a la izquierda», «a la derecha», «arriba» o «abajo» cuando tienes que girarte. Si no, es una pared; cuando no hay otro camino y cortar o romper lo abriría, dice lo que te falta, por ejemplo «No hay camino, hace falta la MO Golpe Roca» o «No hay camino, hacen falta la MO Corte y la medalla Bosque». Una roca de empujar es una pared. |
| Mayúsculas+G | Lleva a tu personaje andando hasta lo elegido, saltando los bordillos que salta el camino. Una flecha o Mayúsculas+G otra vez lo paran. Haciendo surf, va por el agua, sale a tierra donde dice el camino y sigue andando. Donde el camino entra en el agua, se gira hacia ella, pulsa A, responde que sí a la pregunta del juego y sigue cuando ya estás haciendo surf; una flecha o Mayúsculas+G lo paran antes de usar Surf. Donde el camino corta un árbol o rompe una roca, se gira hacia él, pulsa A, responde que sí a la pregunta del juego y sigue cuando ya no está; una flecha o Mayúsculas+G lo paran antes de usar el movimiento, y si respondes que no, se queda ahí. Sin camino, dice lo mismo que G. En la bici, va montado hasta allí, rodeando lo que la bici no puede pisar, y mantiene la marcha que lleves; donde el camino entra en el agua, el juego guarda la bici y desde la otra orilla sigue a pie. En la marcha rápida, cuando lo paras, la bici puede rodar hasta dos pasos más después de «Parado», igual que cuando sueltas tú la flecha; y en la pista para bicis de la Ruta 206, el juego se lleva la bici cuesta abajo después de «Has llegado». |
| H | En un combate, dice el Pokémon rival: nombre, nivel, sexo, vida en porcentaje y estado. |
| Mayúsculas+H | En un combate, dice tu Pokémon: nombre, nivel, sexo, vida y estado. |
| Mayúsculas+E | En un combate, dice cuánta experiencia tiene tu Pokémon para el siguiente nivel. |
| N | En una tienda, dice tu dinero. En la Mochila que se abre para cocinar pokochos, cuántos pokochos tienes. |
| V | En el Gimnasio de Rocavelo, dice qué saco de boxeo golpear ahora y hacia dónde; en el de Pradera, qué botón pisar. |

En la pantalla de datos de un Pokémon, y al olvidar un movimiento (en combate
o fuera de él), J, K y L
recorren sus datos de uno en uno.

Cuando una tecla no tiene nada que decir en ese momento, oyes «Ahora no».

## Lo que se oye

- La pantalla de título: «Pulsa Start», cuando la pantalla lo pide.
- El menú de empezar o continuar partida: la opción elegida y su posición;
  «Continuar» con el nombre, el tiempo de juego, las medallas y la Pokédex.
  Al elegir «Partida nueva» oyes entero el aviso del juego.
- Los textos de las conversaciones, carteles y del profesor Rowan, página
  a página, según aparecen.
- Las listas de opciones de las conversaciones, y los Sí/No, con su
  posición: «Info. controles, 1 de 3».
- La Mochila también cuando se abre para elegir un objeto: para dárselo a un
  Pokémon de tu equipo o del PC, para plantar una baya y para cocinar
  pokochos. Y lo que responde el juego al dar un objeto a un Pokémon de tu
  equipo, con la pregunta de si cambiarlo cuando ya lleva uno.
- El equipo cuando alguien te pide un Pokémon (el borrador de movimientos, un
  tutor, un intercambio, la guardería) o cuando usas, das o enseñas algo de la
  Mochila: lo que pregunta el juego y cada Pokémon, la pregunta de cambiar su
  objeto o de olvidar un movimiento, los movimientos cuyos PP recupera o
  sube un objeto, y lo que pasa. Con una MT, una MO o una piedra evolutiva oyes, en
  lugar de los PS, la palabra del juego que dice si puede aprender el
  movimiento o si la piedra le sirve: «Torterra, APTO, nivel 38».
- El menú que abre S, la Mochila y sus bolsillos,
  y el equipo: cada Pokémon, su menú, cambiar el orden y su página de
  información y las notas del entrenador: naturaleza, cuándo y dónde lo
  conociste (o cuándo y dónde nació, si salió de un huevo), característica
  y sabor favorito, y la página de estadísticas: PS, Ataque, Defensa,
  Ataque Especial, Defensa Especial, Velocidad y la habilidad con su
  descripción.
- La página de movimientos de los datos de un Pokémon: cada movimiento con
  su tipo y sus PP; con A en uno oyes qué hace (clase, potencia, precisión,
  PP y descripción), las flechas los recorren, otra A lo marca para cambiarlo
  de sitio, y lo siguiente que oyes es el orden nuevo.
- Los combates: lo que pasa, el menú de Luchar, Mochila, Pokémon y Huir,
  los movimientos con su tipo y sus PP, las Poké Balls de cada equipo y la
  pantalla para olvidar un movimiento.
- Cuando un Pokémon que ya sabe cuatro movimientos quiere aprender otro fuera
  de un combate (al evolucionar, con una MT o con un tutor): el Sí/No de la
  evolución y la página para elegir cuál olvida. Oyes todo lo que hace el
  movimiento elegido, el nuevo como «Nuevo», y el aviso si no se puede
  olvidar; T lo repite. En sus movimientos de concurso oyes cada uno con sus
  PP. También en el borrador de movimientos, donde la quinta opción es
  «Salir».
- La ventana del equipo del PC: cada Pokémon de tu equipo con su nivel, su
  sexo, el objeto que lleva y su posición, y el botón para salir, «Volver».
  Al dejar Pokémon, A sobre uno abre su menú, que también se oye: la opción
  elegida y su posición, las marcas y si están puestas, la pregunta antes de
  liberarlo, la de en qué caja dejarlo y lo que responde el PC.
- Las tiendas: el menú del dependiente, los objetos con su precio y tu
  dinero.
- El mapa de Sinnoh, con Vuelo, con el Mapa de la Mochila o en la pared de un
  Centro Pokémon: al abrirlo y al mover el cursor oyes el lugar en el que está
  («Ciudad Rocavelo, estás aquí»), y si es una ciudad a la que aún no se puede
  volar, «sin visitar». T lo repite.
- El mapa: los lugares, las salidas a otras rutas, las personas, los
  objetos del suelo y los árboles y rocas, con J, K y L, y el camino hasta
  ellos con G.
- Lo que se examina con A, en la categoría «Para interactuar»: PC,
  televisiones, estanterías, papeleras, pósteres y demás muebles, y estatuas,
  pinturas, máquinas, libros, portales y lo demás, con J, K y L, y el camino
  hasta ello con G. Cada cosa se dice por lo que es; pulsa A para saber lo que
  dice.
- Las salas de entrenadores del gimnasio de Ciudad Corazón: la baldosa azul
  es un lugar más del mapa, con J, K y L la oyes desde cualquier punto de la
  sala, y al pisarla oyes su marca («Baldosa azul: triángulo»). Las puertas
  rojas se oyen por su marca («Puerta triángulo»), todas igual: la que sigue
  es la que tiene la marca de la baldosa.
- El gimnasio de Ciudad Rocavelo: los sacos de boxeo y las pilas de
  neumáticos son obstáculos. Tras los pasos hasta un saco oyes a dónde lo
  mandaría un golpe («Se mueve: derecha 4 hasta neumáticos») o que no se
  mueve. Camina contra un saco para golpearlo: cuando se para oyes cuánto ha
  recorrido y si ha derribado neumáticos.
  ¿Te atascas? V dice el siguiente golpe de un camino más corto hasta la
  líder: «Pista: Saco de boxeo 8, golpéalo hacia arriba», y cuando ya puedes
  llegar, «El camino a la líder está abierto».
- El gimnasio de Ciudad Pradera: sus botones son lugares del mapa, «Botón
  naranja 1», naranjas, verdes y azules, numerados de izquierda a derecha.
  Pisa uno y, cuando el agua se para, lo oyes: «Botón naranja, agua baja»; el
  naranja baja el agua, el verde la deja a media altura y el azul la sube, y
  un botón del color ya pulsado no hace nada. G y Mayúsculas+G solo dan un camino
  que puedes andar con el agua como está, y que no pisa ningún botón que la
  mueva; «No hay camino» significa que antes hay que cambiar el agua.
  ¿Te atascas? V dice el siguiente botón de un camino más corto hasta el
  líder: «Pista: Botón verde 2», y cuando ya puedes llegar, «El camino al
  líder está abierto». Mientras el agua se mueve dice «Ahora no».
- El gimnasio de Ciudad Canal: sus ascensores y plataformas forman parte del
  camino. G dice cada uno como un tramo aparte, «ascensor sube», «ascensor
  baja» o «plataforma a la izquierda» (o a la derecha, arriba, abajo), y
  Mayúsculas+G se monta en ellos: cuando empieza cada trayecto oyes cuál es,
  por ejemplo «Ascensor sube», y el personaje sigue andando cuando se para. Una flecha durante el
  trayecto dice «Parado»; el ascensor termina y el personaje se queda allí. El
  camino es el más corto y no esquiva a los entrenadores: si uno te para para
  combatir, pulsa después Mayúsculas+G otra vez para seguir.
- La cueva de Isla Hierro: tres de sus salas tienen un ascensor, el único paso
  entre su parte alta y la baja. G dice el trayecto en el camino, «ascensor
  sube» o «ascensor baja», y Mayúsculas+G se monta, como en el gimnasio de
  Ciudad Canal. Se usa pisándolo, así que para volver estando encima el
  personaje baja de él y vuelve a subir. Una flecha durante el trayecto dice
  «Parado»; el ascensor termina y te quedas en él.
- El gimnasio de Ciudad Puntaneva: casi todo su suelo es hielo, y un empujón
  hace que el personaje se deslice hasta que algo lo para. G dice cada
  deslizamiento solo con su dirección, «desliza arriba» (o abajo, a la
  izquierda, a la derecha), y los pasos que no deslizan, como siempre. Varios
  seguidos hacia el mismo lado, cada uno con su empujón, se dicen una vez:
  «desliza arriba 6 veces». Mayúsculas+G hace ese camino, un empujón tras
  otro, y rompe las bolas de nieve que haga falta. Una flecha mientras te
  lleva deslizando dice «Parado», y el personaje se queda donde termine ese
  deslizamiento. Mientras se desliza, G dice «Ahora no», y también Mayúsculas+G
  si el deslizamiento es tuyo. El camino no esquiva a los entrenadores: si
  uno te para para combatir, pulsa después Mayúsculas+G otra vez para seguir.

## Lo que todavía no se oye

- El principio de una partida nueva: elegir chico o chica, escribir el
  nombre en el teclado del juego, los textos a pantalla completa y el Sí/No
  que se responde tocando la pantalla. Para empezar, pide ayuda a alguien
  que vea o usa una partida ya empezada.
- Comprar varias unidades en una tienda y vender.
- Elegir un Pokémon para un concurso o para el Frente de Batalla.
- El resto de páginas de los datos de un Pokémon (condición,
  movimientos de concurso, cintas…).
- En el mapa de Sinnoh, buscar un lugar con J, K y L y las descripciones de
  los lugares.
- Carteles, buzones y bayas con J y L.
- El camino de G todavía no empuja rocas, y en los
  puentes puede confundir lo que está encima con lo que está debajo.
- La Pokédex, las cajas del PC (sus nombres, pasar de una a otra y los
  Pokémon que hay en ellas), y muchas otras pantallas.

Lo que se va a hacer después está en la
[lista de historias](stories/index.md).

## Si algo falla

- **No se oye nada al abrir el juego:** comprueba que desbloqueaste los dos
  zip antes de descomprimirlos y que `EmuHawk.exe` está directamente en la
  carpeta `BizHawk`.
- **El juego no responde a las teclas:** pulsa Alt+Tab hasta la ventana
  del juego; la ventana de la herramienta se queda abierta detrás.
- **Se oye algo mal o falta algo:** cuéntalo en una
  [incidencia nueva](https://github.com/MiguelCoello37/pokemon-platino-accesible/issues/new):
  qué estabas haciendo, qué esperabas oír y qué oíste. Puedes escribir en
  español.
