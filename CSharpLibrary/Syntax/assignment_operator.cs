//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule assignment-operator
	//

	[DataContract]
	public class	assignment_operator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule assignment-operator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule assignment-operator
		{
			g_assignment_operator_1 = 1,	// '='

			g_assignment_operator_2 = 2,	// '+='

			g_assignment_operator_3 = 3,	// '-='

			g_assignment_operator_4 = 4,	// '*='

			g_assignment_operator_5 = 5,	// '/='

			g_assignment_operator_6 = 6,	// '%='

			g_assignment_operator_7 = 7,	// '&='

			g_assignment_operator_8 = 8,	// '|='

			g_assignment_operator_9 = 9,	// '^='

			g_assignment_operator_10 = 10,	// '<<='

			g_assignment_operator_11 = 11,	// right-shift-assignment

		};
		#endregion
		#region production markers associated with the syntax rule assignment-operator

		// markers associated with production: assignment-operator -> '='

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '+='

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '-='

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '*='

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '/='

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '%='

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '&='

		public enum production_marker_7 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '|='

		public enum production_marker_8 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '^='

		public enum production_marker_9 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> '<<='

		public enum production_marker_10 : ushort
		{
			final
		};

		// markers associated with production: assignment-operator -> right-shift-assignment

		public enum production_marker_11 : ushort
		{
			m_right_shift_assignment,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule assignment-operator

		// Constructor declaration(s) associated with production(s) of syntax rule assignment-operator

		//
		// Constructor associated with the following production(s)
		// assignment-operator -> '='

		// assignment-operator -> '+='

		// assignment-operator -> '-='

		// assignment-operator -> '*='

		// assignment-operator -> '/='

		// assignment-operator -> '%='

		// assignment-operator -> '&='

		// assignment-operator -> '|='

		// assignment-operator -> '^='

		// assignment-operator -> '<<='

		//

		public assignment_operator (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._assignment_operator_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_assignment_operator_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_equ_op = p_token;
				break;
			case production_kind.g_assignment_operator_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_adde_op = p_token;
				break;
			case production_kind.g_assignment_operator_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_sube_op = p_token;
				break;
			case production_kind.g_assignment_operator_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_mule_op = p_token;
				break;
			case production_kind.g_assignment_operator_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_dive_op = p_token;
				break;
			case production_kind.g_assignment_operator_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_mode_op = p_token;
				break;
			case production_kind.g_assignment_operator_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ande_op = p_token;
				break;
			case production_kind.g_assignment_operator_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ore_op = p_token;
				break;
			case production_kind.g_assignment_operator_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_xore_op = p_token;
				break;
			case production_kind.g_assignment_operator_10:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_lshequ_op = p_token;
				break;
			default:
				{
					string[] args = new string[] { "assignment_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// assignment-operator -> right-shift-assignment

		//

		public assignment_operator (right_shift_assignment p_right_shift_assignment) : base ((uint) ProductionID._assignment_operator_ID, (uint) production_kind.g_assignment_operator_11)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_right_shift_assignment = p_right_shift_assignment;
		}

		public assignment_operator () { }

		// Copy constructor

		public assignment_operator (assignment_operator p_assignment_operator) : base (p_assignment_operator.id, p_assignment_operator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_assignment_operator.appInfo;
			switch ((production_kind) p_assignment_operator.kind)
			{
				case production_kind.g_assignment_operator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_equ_op = (p_assignment_operator.m_equ_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_equ_op) : null) != null) m_equ_op.parent = this;
					break;
				case production_kind.g_assignment_operator_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_adde_op = (p_assignment_operator.m_adde_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_adde_op) : null) != null) m_adde_op.parent = this;
					break;
				case production_kind.g_assignment_operator_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_sube_op = (p_assignment_operator.m_sube_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_sube_op) : null) != null) m_sube_op.parent = this;
					break;
				case production_kind.g_assignment_operator_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_mule_op = (p_assignment_operator.m_mule_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_mule_op) : null) != null) m_mule_op.parent = this;
					break;
				case production_kind.g_assignment_operator_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_dive_op = (p_assignment_operator.m_dive_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_dive_op) : null) != null) m_dive_op.parent = this;
					break;
				case production_kind.g_assignment_operator_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_mode_op = (p_assignment_operator.m_mode_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_mode_op) : null) != null) m_mode_op.parent = this;
					break;
				case production_kind.g_assignment_operator_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ande_op = (p_assignment_operator.m_ande_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_ande_op) : null) != null) m_ande_op.parent = this;
					break;
				case production_kind.g_assignment_operator_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ore_op = (p_assignment_operator.m_ore_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_ore_op) : null) != null) m_ore_op.parent = this;
					break;
				case production_kind.g_assignment_operator_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_xore_op = (p_assignment_operator.m_xore_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_xore_op) : null) != null) m_xore_op.parent = this;
					break;
				case production_kind.g_assignment_operator_10:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_lshequ_op = (p_assignment_operator.m_lshequ_op != null) ? new SyntaxTreeToken (p_assignment_operator.m_lshequ_op) : null) != null) m_lshequ_op.parent = this;
					break;
				case production_kind.g_assignment_operator_11:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_right_shift_assignment = (p_assignment_operator.m_right_shift_assignment != null) ? new right_shift_assignment (p_assignment_operator.m_right_shift_assignment) : null) != null) m_right_shift_assignment.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "assignment_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new assignment_operator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_equ_op?.Dispose ();
			m_adde_op?.Dispose ();
			m_sube_op?.Dispose ();
			m_mule_op?.Dispose ();
			m_dive_op?.Dispose ();
			m_mode_op?.Dispose ();
			m_ande_op?.Dispose ();
			m_ore_op?.Dispose ();
			m_xore_op?.Dispose ();
			m_lshequ_op?.Dispose ();
			m_right_shift_assignment?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule assignment-operator

		// Content changing function(s) associated with production(s) of syntax rule assignment-operator

		//
		// Content changing function associated with following production(s)
		// assignment-operator -> '='

		// assignment-operator -> '+='

		// assignment-operator -> '-='

		// assignment-operator -> '*='

		// assignment-operator -> '/='

		// assignment-operator -> '%='

		// assignment-operator -> '&='

		// assignment-operator -> '|='

		// assignment-operator -> '^='

		// assignment-operator -> '<<='

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_assignment_operator_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_equ_op = p_token;
				break;
			case production_kind.g_assignment_operator_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_adde_op = p_token;
				break;
			case production_kind.g_assignment_operator_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_sube_op = p_token;
				break;
			case production_kind.g_assignment_operator_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_mule_op = p_token;
				break;
			case production_kind.g_assignment_operator_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_dive_op = p_token;
				break;
			case production_kind.g_assignment_operator_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_mode_op = p_token;
				break;
			case production_kind.g_assignment_operator_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ande_op = p_token;
				break;
			case production_kind.g_assignment_operator_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ore_op = p_token;
				break;
			case production_kind.g_assignment_operator_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_xore_op = p_token;
				break;
			case production_kind.g_assignment_operator_10:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_lshequ_op = p_token;
				break;
			default:
				{
					string[] args = new string[] { "assignment_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// assignment-operator -> right-shift-assignment

		//

		public void change(right_shift_assignment p_right_shift_assignment)
		{
			_init ();
			this.kind = (uint) production_kind.g_assignment_operator_11;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_right_shift_assignment = p_right_shift_assignment;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule assignment-operator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				(m_adde_op != null) && m_adde_op.checkInclusion (element) ||
				(m_sube_op != null) && m_sube_op.checkInclusion (element) ||
				(m_mule_op != null) && m_mule_op.checkInclusion (element) ||
				(m_dive_op != null) && m_dive_op.checkInclusion (element) ||
				(m_mode_op != null) && m_mode_op.checkInclusion (element) ||
				(m_ande_op != null) && m_ande_op.checkInclusion (element) ||
				(m_ore_op != null) && m_ore_op.checkInclusion (element) ||
				(m_xore_op != null) && m_xore_op.checkInclusion (element) ||
				(m_lshequ_op != null) && m_lshequ_op.checkInclusion (element) ||
				(m_right_shift_assignment != null) && m_right_shift_assignment.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule assignment-operator

		//
		// emit production tree node associated with any production of syntax rule assignment-operator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_assignment_operator_1:
					// emit syntax tree node associated with production
					// assignment-operator: '='

					s += m_equ_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_2:
					// emit syntax tree node associated with production
					// assignment-operator: '+='

					s += m_adde_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_3:
					// emit syntax tree node associated with production
					// assignment-operator: '-='

					s += m_sube_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_4:
					// emit syntax tree node associated with production
					// assignment-operator: '*='

					s += m_mule_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_5:
					// emit syntax tree node associated with production
					// assignment-operator: '/='

					s += m_dive_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_6:
					// emit syntax tree node associated with production
					// assignment-operator: '%='

					s += m_mode_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_7:
					// emit syntax tree node associated with production
					// assignment-operator: '&='

					s += m_ande_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_8:
					// emit syntax tree node associated with production
					// assignment-operator: '|='

					s += m_ore_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_9:
					// emit syntax tree node associated with production
					// assignment-operator: '^='

					s += m_xore_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_10:
					// emit syntax tree node associated with production
					// assignment-operator: '<<='

					s += m_lshequ_op.Emit (depth - 1);
				break;
				case production_kind.g_assignment_operator_11:
					// emit syntax tree node associated with production
					// assignment-operator: right-shift-assignment

					s += m_right_shift_assignment.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule assignment-operator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "assignment_operator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_assignment_operator_1:
					// emit syntax tree node associated with production
					// assignment-operator: '='

					s += "equ_op";
				break;
				case production_kind.g_assignment_operator_2:
					// emit syntax tree node associated with production
					// assignment-operator: '+='

					s += "adde_op";
				break;
				case production_kind.g_assignment_operator_3:
					// emit syntax tree node associated with production
					// assignment-operator: '-='

					s += "sube_op";
				break;
				case production_kind.g_assignment_operator_4:
					// emit syntax tree node associated with production
					// assignment-operator: '*='

					s += "mule_op";
				break;
				case production_kind.g_assignment_operator_5:
					// emit syntax tree node associated with production
					// assignment-operator: '/='

					s += "dive_op";
				break;
				case production_kind.g_assignment_operator_6:
					// emit syntax tree node associated with production
					// assignment-operator: '%='

					s += "mode_op";
				break;
				case production_kind.g_assignment_operator_7:
					// emit syntax tree node associated with production
					// assignment-operator: '&='

					s += "ande_op";
				break;
				case production_kind.g_assignment_operator_8:
					// emit syntax tree node associated with production
					// assignment-operator: '|='

					s += "ore_op";
				break;
				case production_kind.g_assignment_operator_9:
					// emit syntax tree node associated with production
					// assignment-operator: '^='

					s += "xore_op";
				break;
				case production_kind.g_assignment_operator_10:
					// emit syntax tree node associated with production
					// assignment-operator: '<<='

					s += "lshequ_op";
				break;
				case production_kind.g_assignment_operator_11:
					// emit syntax tree node associated with production
					// assignment-operator: right-shift-assignment

					s += m_right_shift_assignment.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule assignment-operator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule assignment-operator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			assignment_operator.production_kind kind = (assignment_operator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case assignment_operator.production_kind.g_assignment_operator_1:
					// traverse syntax tree node associated with production
					// assignment-operator: '='

						m_equ_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_2:
					// traverse syntax tree node associated with production
					// assignment-operator: '+='

						m_adde_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_3:
					// traverse syntax tree node associated with production
					// assignment-operator: '-='

						m_sube_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_4:
					// traverse syntax tree node associated with production
					// assignment-operator: '*='

						m_mule_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_5:
					// traverse syntax tree node associated with production
					// assignment-operator: '/='

						m_dive_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_6:
					// traverse syntax tree node associated with production
					// assignment-operator: '%='

						m_mode_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_7:
					// traverse syntax tree node associated with production
					// assignment-operator: '&='

						m_ande_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_8:
					// traverse syntax tree node associated with production
					// assignment-operator: '|='

						m_ore_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_9:
					// traverse syntax tree node associated with production
					// assignment-operator: '^='

						m_xore_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_10:
					// traverse syntax tree node associated with production
					// assignment-operator: '<<='

						m_lshequ_op.Visit (visitor, appData);
				break;
				case assignment_operator.production_kind.g_assignment_operator_11:
					// traverse syntax tree node associated with production
					// assignment-operator: right-shift-assignment

						m_right_shift_assignment.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_equ_op?.reparent (this);
			m_adde_op?.reparent (this);
			m_sube_op?.reparent (this);
			m_mule_op?.reparent (this);
			m_dive_op?.reparent (this);
			m_mode_op?.reparent (this);
			m_ande_op?.reparent (this);
			m_ore_op?.reparent (this);
			m_xore_op?.reparent (this);
			m_lshequ_op?.reparent (this);
			m_right_shift_assignment?.reparent (this);
		}

		//
		// initialize object associated with syntax rule assignment-operator
		//

		public void _init ()
		{
			m_equ_op = null;
			m_adde_op = null;
			m_sube_op = null;
			m_mule_op = null;
			m_dive_op = null;
			m_mode_op = null;
			m_ande_op = null;
			m_ore_op = null;
			m_xore_op = null;
			m_lshequ_op = null;
			m_right_shift_assignment = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule assignment-operator

		// counter of all nodes associated with syntax rule assignment-operator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule assignment-operator
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		[DataMember (Name = "m_adde_op")] public SyntaxTreeToken m_adde_op { get; private set; }
		[DataMember (Name = "m_sube_op")] public SyntaxTreeToken m_sube_op { get; private set; }
		[DataMember (Name = "m_mule_op")] public SyntaxTreeToken m_mule_op { get; private set; }
		[DataMember (Name = "m_dive_op")] public SyntaxTreeToken m_dive_op { get; private set; }
		[DataMember (Name = "m_mode_op")] public SyntaxTreeToken m_mode_op { get; private set; }
		[DataMember (Name = "m_ande_op")] public SyntaxTreeToken m_ande_op { get; private set; }
		[DataMember (Name = "m_ore_op")] public SyntaxTreeToken m_ore_op { get; private set; }
		[DataMember (Name = "m_xore_op")] public SyntaxTreeToken m_xore_op { get; private set; }
		[DataMember (Name = "m_lshequ_op")] public SyntaxTreeToken m_lshequ_op { get; private set; }
		[DataMember (Name = "m_right_shift_assignment")] public right_shift_assignment m_right_shift_assignment { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule assignment-operator

		// delegate function (callback) prototype associated with syntax rule assignment-operator
		public delegate bool assignment_operator_Callback (SyntaxTreeCallbackReason reason, assignment_operator.production_kind kind, assignment_operator p_assignment_operator);

		// event associated with syntax rule assignment-operator
		public event assignment_operator_Callback assignment_operator_Event;

		// event trigger associated with syntax rule assignment-operator
		public bool Raise_assignment_operator_Event (SyntaxTreeCallbackReason reason, assignment_operator.production_kind kind, assignment_operator p_assignment_operator)
		{
			bool? status = assignment_operator_Event?.Invoke (reason, kind, p_assignment_operator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule assignment-operator
		//
		// traverse syntax tree node associated with any production of syntax rule assignment-operator
		//

		public void Traverse (assignment_operator p_assignment_operator)
		{
			if (p_assignment_operator.isLocked())
				return;
			p_assignment_operator.dolock();
			assignment_operator.production_kind kind = (assignment_operator.production_kind) p_assignment_operator.kind;
			p_assignment_operator.turn_reset ();
			if (Raise_assignment_operator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_assignment_operator))
			switch (kind)
			{
				case assignment_operator.production_kind.g_assignment_operator_1:
					// traverse syntax tree node associated with production
					// assignment-operator: '='

				break;
				case assignment_operator.production_kind.g_assignment_operator_2:
					// traverse syntax tree node associated with production
					// assignment-operator: '+='

				break;
				case assignment_operator.production_kind.g_assignment_operator_3:
					// traverse syntax tree node associated with production
					// assignment-operator: '-='

				break;
				case assignment_operator.production_kind.g_assignment_operator_4:
					// traverse syntax tree node associated with production
					// assignment-operator: '*='

				break;
				case assignment_operator.production_kind.g_assignment_operator_5:
					// traverse syntax tree node associated with production
					// assignment-operator: '/='

				break;
				case assignment_operator.production_kind.g_assignment_operator_6:
					// traverse syntax tree node associated with production
					// assignment-operator: '%='

				break;
				case assignment_operator.production_kind.g_assignment_operator_7:
					// traverse syntax tree node associated with production
					// assignment-operator: '&='

				break;
				case assignment_operator.production_kind.g_assignment_operator_8:
					// traverse syntax tree node associated with production
					// assignment-operator: '|='

				break;
				case assignment_operator.production_kind.g_assignment_operator_9:
					// traverse syntax tree node associated with production
					// assignment-operator: '^='

				break;
				case assignment_operator.production_kind.g_assignment_operator_10:
					// traverse syntax tree node associated with production
					// assignment-operator: '<<='

				break;
				case assignment_operator.production_kind.g_assignment_operator_11:
					// traverse syntax tree node associated with production
					// assignment-operator: right-shift-assignment

					if (Raise_assignment_operator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_assignment_operator))
						Traverse (p_assignment_operator.m_right_shift_assignment);
					p_assignment_operator.turn_inc ();
					Raise_assignment_operator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_assignment_operator);
				break;
			}
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_assignment_operator);
			p_assignment_operator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule assignment-operator
		//

		public void TraverseCommon (assignment_operator p_assignment_operator)
		{
			assignment_operator.production_kind kind = (assignment_operator.production_kind) p_assignment_operator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_assignment_operator))
			switch (kind)
			{
				case assignment_operator.production_kind.g_assignment_operator_1:
					// traverse syntax tree node associated with production
					// assignment-operator: '='

						TraverseCommon (p_assignment_operator.m_equ_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_2:
					// traverse syntax tree node associated with production
					// assignment-operator: '+='

						TraverseCommon (p_assignment_operator.m_adde_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_3:
					// traverse syntax tree node associated with production
					// assignment-operator: '-='

						TraverseCommon (p_assignment_operator.m_sube_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_4:
					// traverse syntax tree node associated with production
					// assignment-operator: '*='

						TraverseCommon (p_assignment_operator.m_mule_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_5:
					// traverse syntax tree node associated with production
					// assignment-operator: '/='

						TraverseCommon (p_assignment_operator.m_dive_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_6:
					// traverse syntax tree node associated with production
					// assignment-operator: '%='

						TraverseCommon (p_assignment_operator.m_mode_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_7:
					// traverse syntax tree node associated with production
					// assignment-operator: '&='

						TraverseCommon (p_assignment_operator.m_ande_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_8:
					// traverse syntax tree node associated with production
					// assignment-operator: '|='

						TraverseCommon (p_assignment_operator.m_ore_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_9:
					// traverse syntax tree node associated with production
					// assignment-operator: '^='

						TraverseCommon (p_assignment_operator.m_xore_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_10:
					// traverse syntax tree node associated with production
					// assignment-operator: '<<='

						TraverseCommon (p_assignment_operator.m_lshequ_op);
				break;
				case assignment_operator.production_kind.g_assignment_operator_11:
					// traverse syntax tree node associated with production
					// assignment-operator: right-shift-assignment

						TraverseCommon (p_assignment_operator.m_right_shift_assignment);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_assignment_operator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule assignment-operator

		//
		// create syntax tree node associated with production
		// assignment-operator: '='

		//

		public assignment_operator assignment_operator_1 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 1);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_1, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '+='

		//

		public assignment_operator assignment_operator_2 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 2);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_2, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '-='

		//

		public assignment_operator assignment_operator_3 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 3);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_3, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '*='

		//

		public assignment_operator assignment_operator_4 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 4);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_4, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '/='

		//

		public assignment_operator assignment_operator_5 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 5);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_5, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '%='

		//

		public assignment_operator assignment_operator_6 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 6);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_6, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '&='

		//

		public assignment_operator assignment_operator_7 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 7);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_7, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '|='

		//

		public assignment_operator assignment_operator_8 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 8);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_8, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '^='

		//

		public assignment_operator assignment_operator_9 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 9);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_9, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: '<<='

		//

		public assignment_operator assignment_operator_10 (SyntaxTreeToken p_token)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_token, 10);
			p_token.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_10, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// assignment-operator: right-shift-assignment

		//

		public assignment_operator assignment_operator_11 (right_shift_assignment p_right_shift_assignment)
		{
			assignment_operator p_assignment_operator_ref = new assignment_operator(p_right_shift_assignment);
			p_right_shift_assignment.parent = p_assignment_operator_ref;
			Raise_assignment_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, assignment_operator.production_kind.g_assignment_operator_11, p_assignment_operator_ref);
			return p_assignment_operator_ref;
		}
		#endregion
	};
}
