from collections import deque  # for APVerbatim cls

class AbsDictionaryDB:
    def save(self, key: str, value: str):
        """Returns action string"""
        pass

    # noinspection PyMethodMayBeStatic
    def load(self, key: str) -> str:
        _ = key
        return "null"

    def clear(self):
        # "complete data deletion"
        pass


class AlgPart:
    # one part of an algorithm, it is a basic simple action or sub goal
    def __init__(self):
        # set True to stop the entire running active Algorithm
        self.algKillSwitch: bool = False
        # can be used for animations/robotic commands
        self._custom_name: str = self.__class__.__name__

    def action(self, ear: str, skin: str, eye: str) -> str:
        """Returns action string"""
        pass

    def completed(self) -> bool:
        """Has finished ?"""
        pass

    def setName(self, name: str):
        self._custom_name = name

    def myName(self) -> str:
        """Returns the class name"""
        return self._custom_name


class APVerbatim(AlgPart):
    def __init__(self, *sentences: str):
        super().__init__()
        self.sentences = deque(sentences)
        # Handle the case where a single list is passed (like the ArrayList constructor in Java)
        if len(sentences) == 1 and isinstance(sentences[0], list):
            self.sentences = deque(sentences[0])

    def action(self, ear: str, skin: str, eye: str) -> str:
        # Use deque.popleft() safely without try-except
        return self.sentences.popleft() if self.sentences else ""

    def completed(self) -> bool:
        return not self.sentences


# A step-by-step plan to achieve a goal
class Algorithm:

    def __init__(self, algParts: list[AlgPart]):  # list of Mutatable
        super().__init__()
        self.algParts: list[AlgPart] = algParts

    @classmethod
    def from_varargs(cls, *algParts: AlgPart) -> 'Algorithm':
        # Create an instance from varargs
        return cls(list(algParts))

    @property
    def getAlgParts(self) -> list[AlgPart]:
        return self.algParts

    def getSize(self) -> int:
        return len(self.algParts)


# the Kokoro class enables: using a database, inter skill communication and action log monitoring
class Kokoro:
    def __init__(self, absDictionaryDB: AbsDictionaryDB):
        self.grimoireMemento = absDictionaryDB
        self.toHeart: dict[str, str] = {}


# used to transport algorithms to other classes
class Neuron:
    def __init__(self) -> None:
        self._defcons: dict[int, list[Algorithm]] = {}
        for i in range(1, 6):
            self._defcons[i] = []

    def insertAlg(self, priority: int, alg: Algorithm):
        if 0 < priority < 6:
            if len(self._defcons[priority]) < 4:
                self._defcons[priority].append(alg)

    def getAlg(self, defcon: int) -> Algorithm | None:
        if len(self._defcons[defcon]) > 0:
            temp = self._defcons[defcon].pop(0)
            return temp
        return None


class Skill:
    def __init__(self):
        # The variables start with an underscore (_) because they are protected
        self._kokoro: Kokoro|None = None  # consciousness, shallow ref class to enable interskill communications
        self._outAlg: Algorithm|None = None # skills output
        self._outpAlgPriority: int = -1  # defcon 1->5
        self._skill_type: int = 1  # 1:regular, 2:continuous_skill
        self._skill_lobe: int = 1  # 1:logical, 2:hardware, 3:ear, 4:skin, 5:eye Lobe

    def setOutAlg(self, alg: Algorithm, priority:int):
        # priority 1->5, 1 is the highest
        self._outpAlgPriority = priority
        self._outAlg = alg

    def getOutAlg(self) -> Algorithm|None:
        return self._outAlg


    # skill triggers and algorithmic logic
    def input(self, ear: str, skin: str, eye: str):
        pass

    # extraction of skill algorithm to run (if there is one)
    def output(self, neuron: Neuron):
        if self._outAlg is not None:
            neuron.insertAlg(self._outpAlgPriority, self._outAlg)
            self._outpAlgPriority = -1
            self._outAlg = None

    def setKokoro(self, kokoro: Kokoro):
        # use this for telepathic communication between different lobe objects
        self._kokoro = kokoro

    def getKokoro(self):
        return self._kokoro

    # in skill algorithm building shortcut methods:
    def setVerbatimAlg(self, priority: int, *sayThis: str):
        # build a simple output algorithm to speak string by string per think cycle
        self._outAlg = Algorithm.from_varargs(APVerbatim(*sayThis))
        self._outpAlgPriority = priority  # 1->5 1 is the highest algorithm priority

    def setSimpleAlg(self, *sayThis: str):
        # Shortcut to build a simple algorithm
        self._outAlg = Algorithm.from_varargs(APVerbatim(*sayThis))
        self._outpAlgPriority = 4  # 1->5 1 is the highest algorithm priority

    def setVerbatimAlgFromList(self, priority: int, sayThis: list[str]):
        # build a simple output algorithm to speak string by string per think cycle
        # uses list param
        self._outAlg = Algorithm.from_varargs(APVerbatim(*sayThis))
        self._outpAlgPriority = priority  # 1->5 1 is the highest algorithm priority

    def algPartsFusion(self, priority: int, *algParts: AlgPart):
        self._outAlg = Algorithm.from_varargs(*algParts)
        self._outpAlgPriority = priority  # 1->5 1 is the highest algorithm priority

    def pendingAlgorithm(self) -> bool:
        # is an algorithm pending?
        return self._outAlg is not None

    # Getter and Setter for skill_type
    def get_skill_type(self) -> int:
        return self._skill_type

    def set_skill_type(self, skill_type: int):
        # 1:regular, 2:continuous_skill
        if skill_type in (1, 2):
            self._skill_type = skill_type

    # Getter and Setter for skill_lobe
    def get_skill_lobe(self) -> int:
        return self._skill_lobe

    def set_skill_lobe(self, skill_lobe: int):
        # 1:logical, 2:hardware, 3:ear, 4:skin, 5:eye Lobe
        if 1 <= skill_lobe <= 5:
            self._skill_lobe = skill_lobe

    def manifest(self):
        # runs when the skill is added, used for life cycle processes(if needed)
        return

    def ghost(self):
        # runs when the skill is removed, used for life cycle processes(if needed)
        return

    def skillNotes(self, param: str) -> str:
        return "notes unknown"

    @property
    def skill_name(self) -> str:
        return self.__class__.__name__


class DiHelloWorld(Skill):
    def __init__(self):
        super().__init__()

    # Override
    def input(self, ear: str, skin: str, eye: str):
        if ear == "hello":
            self.setVerbatimAlg(4, "hello world")  # 1->5 1 is the highest algorithm priority

    def skillNotes(self, param: str) -> str:
        if param == "notes":
            return "plain hello world skill"
        elif param == "triggers":
            return "say hello"
        return "note unavailable"


class Cerebellum:
    # runs an algorithm
    def __init__(self) -> None:
        self.fin: int = -1
        self.at: int = -1
        self.incrementAt: bool = False
        self.alg: Algorithm
        self.alg = None
        self.isActive: bool = False
        self.emot: str = ""

    def advanceInAlg(self):
        if self.incrementAt:
            self.incrementAt = False
            self.at += 1
            if self.at == self.fin:
                self.isActive = False

    def getAt(self) -> int:
        return self.at

    def getEmot(self) -> str:
        return self.emot

    def setAlgorithm(self, algorithm: Algorithm):
        if not self.isActive and algorithm.getSize() > 0:
            self.alg = algorithm
            self.at = 0
            self.fin = algorithm.getSize()
            self.isActive = True
            self.emot = self.alg.getAlgParts[self.at].myName()

    def isActiveMethod(self) -> bool:
        return self.isActive

    def act(self, ear: str, skin: str, eye: str) -> str:
        axnStr: str = ""
        if not self.isActive:
            return axnStr
        if self.at < self.fin:
            axnStr = self.alg.getAlgParts[self.at].action(ear, skin, eye)
            self.emot = self.alg.getAlgParts[self.at].myName()
            if self.alg.getAlgParts[self.at].completed():
                self.incrementAt = True
        return axnStr

    def deActivateAlg(self):
        # stop the entire running active Algorithm
        self.isActive = self.isActive and not self.alg.getAlgParts[self.at].algKillSwitch


class Fusion:
    def __init__(self):
        self._emot: str = ""
        self.ceraArr: list[Cerebellum] = [Cerebellum() for _ in range(5)]
        self._result: str = ""

    def getEmot(self) -> str:
        return self._emot

    def loadAlgs(self, neuron: Neuron):
        for i in range(1, 6):
            if not self.ceraArr[i - 1].isActive:
                temp: Algorithm = neuron.getAlg(i)
                if temp is not None:
                    self.ceraArr[i - 1].setAlgorithm(temp)

    def runAlgs(self, ear: str, skin: str, eye: str) -> str:
        self._result = ""
        for i in range(5):
            if not self.ceraArr[i].isActive:
                continue
            self._result = self.ceraArr[i].act(ear, skin, eye)
            self._emot = self.ceraArr[i].getEmot()
            self.ceraArr[i].deActivateAlg()  # check the part that just ran
            self.ceraArr[i].advanceInAlg()  # then move on
            return self._result
        self._emot = ""
        return self._result


class Lobe:

    def __init__(self):
        super().__init__()
        self.dClasses: list[Skill] = []
        self._fusion: Fusion = Fusion()
        self._neuron: Neuron = Neuron()
        self._kokoro: Kokoro = Kokoro(AbsDictionaryDB())  # soul
        self._isThinking: bool = False
        self.alg_triggered: bool = False
        self.cts_skills: list[Skill] = []

    def setDatabase(self, absDictionaryDB: AbsDictionaryDB):
        self._kokoro.grimoireMemento = absDictionaryDB

    def add_regular_skill(self, skill: Skill):
        # add a skill (builder design pattern)
        if self._isThinking:
            return
        skill.set_skill_type(1)
        skill.setKokoro(self._kokoro)
        self.dClasses.append(skill)
        skill.manifest()

    def add_continuous_skill(self, skill: Skill):
        if self._isThinking:
            return
        skill.set_skill_type(2)
        skill.setKokoro(self._kokoro)
        self.cts_skills.append(skill)
        skill.manifest()

    def clear_regular_skills(self):
        if self._isThinking:
            return
        for skill in self.dClasses:
            skill.ghost()
        self.dClasses.clear()

    def clear_continuous_skills(self):
        if self._isThinking:
            return
        for skill in self.cts_skills:
            skill.ghost()
        self.cts_skills.clear()

    def clear_all_skills(self):
        self.clear_regular_skills()
        self.clear_continuous_skills()

    def remove_logical_skill(self, skill: Skill):
        if self._isThinking:
            return
        if skill not in self.dClasses:
            return
        self.dClasses.remove(skill)
        skill.ghost()

    def remove_continuous_skill(self, skill: Skill):
        if self._isThinking:
            return
        if skill not in self.cts_skills:
            return
        self.cts_skills.remove(skill)
        skill.ghost()

    def remove_skill(self, skill: Skill):
        if skill.get_skill_type() == 1:
            self.remove_logical_skill(skill)
        else:
            self.remove_continuous_skill(skill)

    def containsSkill(self, skill: Skill) -> bool:
        return skill in self.dClasses or skill in self.cts_skills

    def think(self, ear: str, skin: str, eye: str) -> str:
        self.alg_triggered = False
        self._isThinking = True
        for dCls in self.dClasses:
            self.inOut(dCls, ear, skin, eye)
        for d_cls2 in self.cts_skills:
            if self.alg_triggered:
                break
            self.inOut(d_cls2, ear, skin, eye)
        self._isThinking = False
        self._fusion.loadAlgs(self._neuron)
        return self._fusion.runAlgs(ear, skin, eye)

    def getSoulEmotion(self) -> str:
        return self._fusion.getEmot()

    def inOut(self, dClass: Skill, ear: str, skin: str, eye: str):
        dClass.input(ear, skin, eye)
        if dClass.pendingAlgorithm():
            self.alg_triggered = True
        dClass.output(self._neuron)

    def getKokoro(self) -> Kokoro:
        # several lobes can use the same soul
        return self._kokoro

    def setKokoro(self, kokoro: Kokoro):
        # use this for telepathic communication between different lobe objects
        self._kokoro = kokoro

    def get_skill_list(self) -> list[str]:
        result: list[str] = []
        for skill in self.dClasses:
            result.append(skill.__class__.__name__)
        return result

    def get_fused_skills(self) -> list[Skill]:
        """Returns a fusion list containing both dClasses (regular skills) and cts_skills (continuous skills)."""
        return self.dClasses + self.cts_skills

    def add_skill(self, skill: Skill):
        """
        Automatically adds a skill to the correct category based on its type.
        No manual classification needed—just pass the skill and let the system handle it.
        """
        if skill.get_skill_type() == 1:
            self.add_regular_skill(skill)
        else:
            self.add_continuous_skill(skill)


class Brain:
    # c'tor
    def __init__(self):
        self._tick_interval: float = 1.0  # seconds, default tick cadence
        self._emotion: str = ""
        self._logicLobeOutput: str = ""
        self.logicLobe: Lobe = Lobe()
        self.hardwareLobe: Lobe = Lobe()
        self.ear: Lobe = Lobe()
        self.skin: Lobe = Lobe()
        self.eye: Lobe = Lobe()
        Brain.imprintSoul(self.logicLobe.getKokoro(), self.hardwareLobe, self.ear, self.skin, self.eye)

    def get_tick_interval(self) -> float:
        return self._tick_interval

    def set_tick_interval(self, tick_interval: float):
        if tick_interval > 0:
            self._tick_interval = tick_interval

    @staticmethod
    def imprintSoul(kokoro: Kokoro, *args: Lobe):
        for arg in args:
            arg.setKokoro(kokoro)

    # ret active alg part representing emotion
    def getEmotion(self) -> str:
        return self._emotion

    # ret feedback (last output)
    def getLogicLobeOutput(self) -> str:
        return self._logicLobeOutput

    def set_database(self, db: AbsDictionaryDB):
        # sets same database to all lobes
        self.logicLobe.setDatabase(db)

    # live
    def doIt(self, ear: str, skin: str, eye: str):
        self._logicLobeOutput = self.logicLobe.think(ear, skin, eye)
        self._emotion = self.logicLobe.getSoulEmotion()
        self.hardwareLobe.think(self._logicLobeOutput, skin, eye)

    def add_skill(self, skill: Skill):
        """
        Adds a skill to the correct Lobe based on its skill_lobe attribute.
        Just pass the skill—the Brain handles where it belongs.
        """
        match skill.get_skill_lobe():
            case 1:  # Logical skill
                self.logicLobe.add_skill(skill)
            case 2:  # Hardware skill
                self.hardwareLobe.add_skill(skill)
            case 3:  # Ear skill
                self.ear.add_skill(skill)
            case 4:  # Skin skill
                self.skin.add_skill(skill)
            case 5:  # Eye skill
                self.eye.add_skill(skill)

    def add_skills(self, *skills: Skill):
        for skill in skills:
            self.add_skill(skill)

    def remove_skill(self, skill: Skill):
        """
        Removes a skill from the correct Lobe based on its skill_lobe attribute.
        Just pass the skill—the Brain handles its removal.
        """
        match skill.get_skill_lobe():
            case 1:  # Logical skill
                self.logicLobe.remove_skill(skill)
            case 2:  # Hardware skill
                self.hardwareLobe.remove_skill(skill)
            case 3:  # Ear skill
                self.ear.remove_skill(skill)
            case 4:  # Skin skill
                self.skin.remove_skill(skill)
            case 5:  # Eye skill
                self.eye.remove_skill(skill)

    def contains_skill(self, skill: Skill) -> bool:
        """
        Checks the lobe the skill belongs to (by its skill_lobe attribute),
        in both the regular and continuous lists.
        """
        match skill.get_skill_lobe():
            case 1:
                return self.logicLobe.containsSkill(skill)
            case 2:
                return self.hardwareLobe.containsSkill(skill)
            case 3:
                return self.ear.containsSkill(skill)
            case 4:
                return self.skin.containsSkill(skill)
            case 5:
                return self.eye.containsSkill(skill)
        return False

    def chained(self, skill: Skill) -> 'Brain':
        # chained add skill
        self.add_skill(skill)
        return self

    def think_default(self, keyIn: str):
        if bool(keyIn):
            # handles typed inputs(keyIn)
            self.doIt(keyIn, "", "")  # the string is not empty
        else:
            # the string is empty, process with sensory inputs
            self.doIt(self.ear.think("", "", ""), self.skin.think("", "", ""), self.eye.think("", "", ""))

    def think(self):
        # overload of think method because Python does not support it
        self.doIt(self.ear.think("", "", ""), self.skin.think("", "", ""), self.eye.think("", "", ""))


class DiSysOut(Skill):
    def __init__(self):
        super().__init__()
        self.set_skill_type(2)  # continuous skill
        self.set_skill_lobe(2)  # hardware lobe

    def input(self, ear: str, skin: str, eye: str):
        if ear and "#" not in ear:
            print(ear)

    def skillNotes(self, param: str) -> str:
        if param == "notes":
            return "prints to console"
        elif param == "triggers":
            return "automatic for any input"
        return "note unavailable"


# ✦･ﾟ:*✧･ﾟ:*  ═══════════════════════════════════════════════  *:･ﾟ✧*:･ﾟ✦
#                  ⚜  ARCANE DESIGN CONTRACT  ⚜
# ✦･ﾟ:*✧･ﾟ:*  ═══════════════════════════════════════════════  *:･ﾟ✧*:･ﾟ✦
# These are deliberate choices, not oversights. Review the code against them.
# Typical use is through Brain.
#
# ✧ ─────────────── ⛧  THE NINE SEALS  ⛧ ─────────────── ✧
#
# ⛧ I: Algorithm priority is always 1->5 (classic defcon levels). It is intentionally
#    not validated: checks cost time, and every fraction of a second matters.
#    Passing any other value is a caller error. (-1 in Skill is only the internal
#    "nothing pending" value.)
# ⛧ II: Skills do not raise errors, so the think cycle has no exception handling.
# ⛧ III: Algorithms and AlgParts are single-use: build new ones for every send.
#    Reusing them is a caller error, so there is no reset logic.
# ⛧ IV: Each priority level queues at most 4 algorithms; extras are dropped.
# ⛧ V: Regular skills run every think cycle. Continuous skills are checked after them,
#    in the order added, only while nothing has triggered in the current cycle.
#    Skipped skills are not removed; they are checked again next cycle.
# ⛧ VI: AlgPart, Skill and AbsDictionaryDB are base classes. Subclasses override what
#    they need; the default bodies are placeholders.
# ⛧ VII: A skill's type and lobe are set before it is added and stay fixed while equipped.
# ⛧ VIII: A lobe ignores add/remove calls on itself while its skills are being checked.
#    Change skills through an AlgPart instead.
# ⛧ IX: Algorithm management follows DEFCON logic. Priority 1 is the most urgent level,
#    5 the least. Each level runs its own algorithm, but only the most urgent active
#    level acts in a given think cycle, so an urgent algorithm (fight or flight)
#    pauses any less urgent one. The paused algorithm keeps its position and resumes
#    when the urgent one finishes. Less urgent algorithms waiting in the meantime
#    is the intended behavior, not starvation or a lost step.
#
# ✧ ─────────────── ☽  REVIEW SCOPE  ☾ ─────────────── ✧
# Assume a competent caller who uses the classes as intended.
# Report only bugs: wrong behavior that happens under intended use.
# Do not report misuse scenarios, defensive checks, style, naming or optional cleanup.
# "No bugs found" is a complete answer; add nothing to fill it out.
#
# ✧ ─────────────── ✶  REVIEWER NOTE  ✶ ─────────────── ✧
# Reviewer note: Lobe.setKokoro is an advanced, optional feature (e.g. telepathy
# between AIs). It intentionally does not update skills already added.
# ✦･ﾟ:*✧･ﾟ:*  ═══════════════════════════════════════════════  *:･ﾟ✧*:･ﾟ✦