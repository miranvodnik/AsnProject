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
	// class associated with syntax rule argument-value
	//

	[DataContract]
	public class	argument_value : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule argument-value
		public enum production_kind : ushort	// enumerated production(s) of syntax rule argument-value
		{
			g_argument_value_1 = 1,	// expression

			g_argument_value_2 = 2,	// in variable-reference

			g_argument_value_3 = 3,	// ref variable-reference

			g_argument_value_4 = 4,	// out variable-reference

		};
		#endregion
		#region production markers associated with the syntax rule argument-value

		// markers associated with production: argument-value -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: argument-value -> in variable-reference

		public enum production_marker_2 : ushort
		{
			m_variable_reference,
			final
		};

		// markers associated with production: argument-value -> ref variable-reference

		public enum production_marker_3 : ushort
		{
			m_variable_reference,
			final
		};

		// markers associated with production: argument-value -> out variable-reference

		public enum production_marker_4 : ushort
		{
			m_variable_reference,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule argument-value

		// Constructor declaration(s) associated with production(s) of syntax rule argument-value

		//
		// Constructor associated with the following production(s)
		// argument-value -> expression

		//

		public argument_value (expression p_expression) : base ((uint) ProductionID._argument_value_ID, (uint) production_kind.g_argument_value_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		//
		// Constructor associated with the following production(s)
		// argument-value -> in variable-reference

		// argument-value -> ref variable-reference

		// argument-value -> out variable-reference

		//

		public argument_value (SyntaxTreeToken p_token, variable_reference p_variable_reference, int kind) : base ((uint) ProductionID._argument_value_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_argument_value_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_in = p_token;
				children[1] = m_variable_reference = p_variable_reference;
				break;
			case production_kind.g_argument_value_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_ref = p_token;
				children[1] = m_variable_reference = p_variable_reference;
				break;
			case production_kind.g_argument_value_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children[0] = m_out = p_token;
				children[1] = m_variable_reference = p_variable_reference;
				break;
			default:
				{
					string[] args = new string[] { "argument_value" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public argument_value () { }

		// Copy constructor

		public argument_value (argument_value p_argument_value) : base (p_argument_value.id, p_argument_value.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_argument_value.appInfo;
			switch ((production_kind) p_argument_value.kind)
			{
				case production_kind.g_argument_value_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_argument_value.m_expression != null) ? new expression (p_argument_value.m_expression) : null) != null) m_expression.parent = this;
					break;
				case production_kind.g_argument_value_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_in = (p_argument_value.m_in != null) ? new SyntaxTreeToken (p_argument_value.m_in) : null) != null) m_in.parent = this;
					if ((children [1] = m_variable_reference = (p_argument_value.m_variable_reference != null) ? new variable_reference (p_argument_value.m_variable_reference) : null) != null) m_variable_reference.parent = this;
					break;
				case production_kind.g_argument_value_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_ref = (p_argument_value.m_ref != null) ? new SyntaxTreeToken (p_argument_value.m_ref) : null) != null) m_ref.parent = this;
					if ((children [1] = m_variable_reference = (p_argument_value.m_variable_reference != null) ? new variable_reference (p_argument_value.m_variable_reference) : null) != null) m_variable_reference.parent = this;
					break;
				case production_kind.g_argument_value_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_out = (p_argument_value.m_out != null) ? new SyntaxTreeToken (p_argument_value.m_out) : null) != null) m_out.parent = this;
					if ((children [1] = m_variable_reference = (p_argument_value.m_variable_reference != null) ? new variable_reference (p_argument_value.m_variable_reference) : null) != null) m_variable_reference.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "argument_value" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new argument_value (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();
			m_in?.Dispose ();
			m_variable_reference?.Dispose ();
			m_ref?.Dispose ();
			m_out?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule argument-value

		// Content changing function(s) associated with production(s) of syntax rule argument-value

		//
		// Content changing function associated with following production(s)
		// argument-value -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_argument_value_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// argument-value -> in variable-reference

		// argument-value -> ref variable-reference

		// argument-value -> out variable-reference

		//

		public void change(SyntaxTreeToken p_token, variable_reference p_variable_reference, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_argument_value_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_in = p_token;
				children [1] = m_variable_reference = p_variable_reference;
				break;
			case production_kind.g_argument_value_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_ref = p_token;
				children [1] = m_variable_reference = p_variable_reference;
				break;
			case production_kind.g_argument_value_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
				children [0] = m_out = p_token;
				children [1] = m_variable_reference = p_variable_reference;
				break;
			default:
				{
					string[] args = new string[] { "argument_value" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule argument-value
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_in != null) && m_in.checkInclusion (element) ||
				(m_variable_reference != null) && m_variable_reference.checkInclusion (element) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				(m_out != null) && m_out.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule argument-value

		//
		// emit production tree node associated with any production of syntax rule argument-value
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_argument_value_1:
					// emit syntax tree node associated with production
					// argument-value: expression

					s += m_expression.Emit (depth - 1);
				break;
				case production_kind.g_argument_value_2:
					// emit syntax tree node associated with production
					// argument-value: in variable-reference

					s += m_in.Emit (depth - 1);
					s += " ";
					s += m_variable_reference.Emit (depth - 1);
				break;
				case production_kind.g_argument_value_3:
					// emit syntax tree node associated with production
					// argument-value: ref variable-reference

					s += m_ref.Emit (depth - 1);
					s += " ";
					s += m_variable_reference.Emit (depth - 1);
				break;
				case production_kind.g_argument_value_4:
					// emit syntax tree node associated with production
					// argument-value: out variable-reference

					s += m_out.Emit (depth - 1);
					s += " ";
					s += m_variable_reference.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule argument-value
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "argument_value (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_argument_value_1:
					// emit syntax tree node associated with production
					// argument-value: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_argument_value_2:
					// emit syntax tree node associated with production
					// argument-value: in variable-reference

					s += "in";
					s += ' ';
					s += m_variable_reference.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_argument_value_3:
					// emit syntax tree node associated with production
					// argument-value: ref variable-reference

					s += "ref";
					s += ' ';
					s += m_variable_reference.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_argument_value_4:
					// emit syntax tree node associated with production
					// argument-value: out variable-reference

					s += "out";
					s += ' ';
					s += m_variable_reference.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule argument-value

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule argument-value with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			argument_value.production_kind kind = (argument_value.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case argument_value.production_kind.g_argument_value_1:
					// traverse syntax tree node associated with production
					// argument-value: expression

						m_expression.Visit (visitor, appData);
				break;
				case argument_value.production_kind.g_argument_value_2:
					// traverse syntax tree node associated with production
					// argument-value: in variable-reference

						m_in.Visit (visitor, appData);
						m_variable_reference.Visit (visitor, appData);
				break;
				case argument_value.production_kind.g_argument_value_3:
					// traverse syntax tree node associated with production
					// argument-value: ref variable-reference

						m_ref.Visit (visitor, appData);
						m_variable_reference.Visit (visitor, appData);
				break;
				case argument_value.production_kind.g_argument_value_4:
					// traverse syntax tree node associated with production
					// argument-value: out variable-reference

						m_out.Visit (visitor, appData);
						m_variable_reference.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
			m_in?.reparent (this);
			m_variable_reference?.reparent (this);
			m_ref?.reparent (this);
			m_out?.reparent (this);
		}

		//
		// initialize object associated with syntax rule argument-value
		//

		public void _init ()
		{
			m_expression = null;
			m_in = null;
			m_variable_reference = null;
			m_ref = null;
			m_out = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule argument-value

		// counter of all nodes associated with syntax rule argument-value
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule argument-value
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_in")] public SyntaxTreeToken m_in { get; private set; }
		[DataMember (Name = "m_variable_reference")] public variable_reference m_variable_reference { get; private set; }
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		[DataMember (Name = "m_out")] public SyntaxTreeToken m_out { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule argument-value

		// delegate function (callback) prototype associated with syntax rule argument-value
		public delegate bool argument_value_Callback (SyntaxTreeCallbackReason reason, argument_value.production_kind kind, argument_value p_argument_value);

		// event associated with syntax rule argument-value
		public event argument_value_Callback argument_value_Event;

		// event trigger associated with syntax rule argument-value
		public bool Raise_argument_value_Event (SyntaxTreeCallbackReason reason, argument_value.production_kind kind, argument_value p_argument_value)
		{
			bool? status = argument_value_Event?.Invoke (reason, kind, p_argument_value);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule argument-value
		//
		// traverse syntax tree node associated with any production of syntax rule argument-value
		//

		public void Traverse (argument_value p_argument_value)
		{
			if (p_argument_value.isLocked())
				return;
			p_argument_value.dolock();
			argument_value.production_kind kind = (argument_value.production_kind) p_argument_value.kind;
			p_argument_value.turn_reset ();
			if (Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_argument_value))
			switch (kind)
			{
				case argument_value.production_kind.g_argument_value_1:
					// traverse syntax tree node associated with production
					// argument-value: expression

					if (Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_value))
						Traverse (p_argument_value.m_expression);
					p_argument_value.turn_inc ();
					Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_value);
				break;
				case argument_value.production_kind.g_argument_value_2:
					// traverse syntax tree node associated with production
					// argument-value: in variable-reference

					if (Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_value))
						Traverse (p_argument_value.m_variable_reference);
					p_argument_value.turn_inc ();
					Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_value);
				break;
				case argument_value.production_kind.g_argument_value_3:
					// traverse syntax tree node associated with production
					// argument-value: ref variable-reference

					if (Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_value))
						Traverse (p_argument_value.m_variable_reference);
					p_argument_value.turn_inc ();
					Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_value);
				break;
				case argument_value.production_kind.g_argument_value_4:
					// traverse syntax tree node associated with production
					// argument-value: out variable-reference

					if (Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_value))
						Traverse (p_argument_value.m_variable_reference);
					p_argument_value.turn_inc ();
					Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_argument_value);
				break;
			}
			Raise_argument_value_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_argument_value);
			p_argument_value.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule argument-value
		//

		public void TraverseCommon (argument_value p_argument_value)
		{
			argument_value.production_kind kind = (argument_value.production_kind) p_argument_value.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_argument_value))
			switch (kind)
			{
				case argument_value.production_kind.g_argument_value_1:
					// traverse syntax tree node associated with production
					// argument-value: expression

						TraverseCommon (p_argument_value.m_expression);
				break;
				case argument_value.production_kind.g_argument_value_2:
					// traverse syntax tree node associated with production
					// argument-value: in variable-reference

						TraverseCommon (p_argument_value.m_in);
						TraverseCommon (p_argument_value.m_variable_reference);
				break;
				case argument_value.production_kind.g_argument_value_3:
					// traverse syntax tree node associated with production
					// argument-value: ref variable-reference

						TraverseCommon (p_argument_value.m_ref);
						TraverseCommon (p_argument_value.m_variable_reference);
				break;
				case argument_value.production_kind.g_argument_value_4:
					// traverse syntax tree node associated with production
					// argument-value: out variable-reference

						TraverseCommon (p_argument_value.m_out);
						TraverseCommon (p_argument_value.m_variable_reference);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_argument_value);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule argument-value

		//
		// create syntax tree node associated with production
		// argument-value: expression

		//

		public argument_value argument_value_1 (expression p_expression)
		{
			argument_value p_argument_value_ref = new argument_value(p_expression);
			p_expression.parent = p_argument_value_ref;
			Raise_argument_value_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_value.production_kind.g_argument_value_1, p_argument_value_ref);
			return p_argument_value_ref;
		}

		//
		// create syntax tree node associated with production
		// argument-value: in variable-reference

		//

		public argument_value argument_value_2 (SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			argument_value p_argument_value_ref = new argument_value(p_token, p_variable_reference, 2);
			p_token.parent = p_argument_value_ref;
			p_variable_reference.parent = p_argument_value_ref;
			Raise_argument_value_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_value.production_kind.g_argument_value_2, p_argument_value_ref);
			return p_argument_value_ref;
		}

		//
		// create syntax tree node associated with production
		// argument-value: ref variable-reference

		//

		public argument_value argument_value_3 (SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			argument_value p_argument_value_ref = new argument_value(p_token, p_variable_reference, 3);
			p_token.parent = p_argument_value_ref;
			p_variable_reference.parent = p_argument_value_ref;
			Raise_argument_value_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_value.production_kind.g_argument_value_3, p_argument_value_ref);
			return p_argument_value_ref;
		}

		//
		// create syntax tree node associated with production
		// argument-value: out variable-reference

		//

		public argument_value argument_value_4 (SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			argument_value p_argument_value_ref = new argument_value(p_token, p_variable_reference, 4);
			p_token.parent = p_argument_value_ref;
			p_variable_reference.parent = p_argument_value_ref;
			Raise_argument_value_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, argument_value.production_kind.g_argument_value_4, p_argument_value_ref);
			return p_argument_value_ref;
		}
		#endregion
	};
}
