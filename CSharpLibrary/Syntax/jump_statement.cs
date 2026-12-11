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
	// class associated with syntax rule jump-statement
	//

	[DataContract]
	public class	jump_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule jump-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule jump-statement
		{
			g_jump_statement_1 = 1,	// break-statement

			g_jump_statement_2 = 2,	// continue-statement

			g_jump_statement_3 = 3,	// goto-statement

			g_jump_statement_4 = 4,	// return-statement

			g_jump_statement_5 = 5,	// throw-statement

		};
		#endregion
		#region production markers associated with the syntax rule jump-statement

		// markers associated with production: jump-statement -> break-statement

		public enum production_marker_1 : ushort
		{
			m_break_statement,
			final
		};

		// markers associated with production: jump-statement -> continue-statement

		public enum production_marker_2 : ushort
		{
			m_continue_statement,
			final
		};

		// markers associated with production: jump-statement -> goto-statement

		public enum production_marker_3 : ushort
		{
			m_goto_statement,
			final
		};

		// markers associated with production: jump-statement -> return-statement

		public enum production_marker_4 : ushort
		{
			m_return_statement,
			final
		};

		// markers associated with production: jump-statement -> throw-statement

		public enum production_marker_5 : ushort
		{
			m_throw_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule jump-statement

		// Constructor declaration(s) associated with production(s) of syntax rule jump-statement

		//
		// Constructor associated with the following production(s)
		// jump-statement -> break-statement

		//

		public jump_statement (break_statement p_break_statement) : base ((uint) ProductionID._jump_statement_ID, (uint) production_kind.g_jump_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_break_statement = p_break_statement;
		}

		//
		// Constructor associated with the following production(s)
		// jump-statement -> continue-statement

		//

		public jump_statement (continue_statement p_continue_statement) : base ((uint) ProductionID._jump_statement_ID, (uint) production_kind.g_jump_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_continue_statement = p_continue_statement;
		}

		//
		// Constructor associated with the following production(s)
		// jump-statement -> goto-statement

		//

		public jump_statement (goto_statement p_goto_statement) : base ((uint) ProductionID._jump_statement_ID, (uint) production_kind.g_jump_statement_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_goto_statement = p_goto_statement;
		}

		//
		// Constructor associated with the following production(s)
		// jump-statement -> return-statement

		//

		public jump_statement (return_statement p_return_statement) : base ((uint) ProductionID._jump_statement_ID, (uint) production_kind.g_jump_statement_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_return_statement = p_return_statement;
		}

		//
		// Constructor associated with the following production(s)
		// jump-statement -> throw-statement

		//

		public jump_statement (throw_statement p_throw_statement) : base ((uint) ProductionID._jump_statement_ID, (uint) production_kind.g_jump_statement_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_throw_statement = p_throw_statement;
		}

		public jump_statement () { }

		// Copy constructor

		public jump_statement (jump_statement p_jump_statement) : base (p_jump_statement.id, p_jump_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_jump_statement.appInfo;
			switch ((production_kind) p_jump_statement.kind)
			{
				case production_kind.g_jump_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_break_statement = (p_jump_statement.m_break_statement != null) ? new break_statement (p_jump_statement.m_break_statement) : null) != null) m_break_statement.parent = this;
					break;
				case production_kind.g_jump_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_continue_statement = (p_jump_statement.m_continue_statement != null) ? new continue_statement (p_jump_statement.m_continue_statement) : null) != null) m_continue_statement.parent = this;
					break;
				case production_kind.g_jump_statement_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_goto_statement = (p_jump_statement.m_goto_statement != null) ? new goto_statement (p_jump_statement.m_goto_statement) : null) != null) m_goto_statement.parent = this;
					break;
				case production_kind.g_jump_statement_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_return_statement = (p_jump_statement.m_return_statement != null) ? new return_statement (p_jump_statement.m_return_statement) : null) != null) m_return_statement.parent = this;
					break;
				case production_kind.g_jump_statement_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_throw_statement = (p_jump_statement.m_throw_statement != null) ? new throw_statement (p_jump_statement.m_throw_statement) : null) != null) m_throw_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "jump_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new jump_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_break_statement?.Dispose ();
			m_continue_statement?.Dispose ();
			m_goto_statement?.Dispose ();
			m_return_statement?.Dispose ();
			m_throw_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule jump-statement

		// Content changing function(s) associated with production(s) of syntax rule jump-statement

		//
		// Content changing function associated with following production(s)
		// jump-statement -> break-statement

		//

		public void change(break_statement p_break_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_jump_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_break_statement = p_break_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// jump-statement -> continue-statement

		//

		public void change(continue_statement p_continue_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_jump_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_continue_statement = p_continue_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// jump-statement -> goto-statement

		//

		public void change(goto_statement p_goto_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_jump_statement_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_goto_statement = p_goto_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// jump-statement -> return-statement

		//

		public void change(return_statement p_return_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_jump_statement_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_return_statement = p_return_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// jump-statement -> throw-statement

		//

		public void change(throw_statement p_throw_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_jump_statement_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_throw_statement = p_throw_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule jump-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_break_statement != null) && m_break_statement.checkInclusion (element) ||
				(m_continue_statement != null) && m_continue_statement.checkInclusion (element) ||
				(m_goto_statement != null) && m_goto_statement.checkInclusion (element) ||
				(m_return_statement != null) && m_return_statement.checkInclusion (element) ||
				(m_throw_statement != null) && m_throw_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule jump-statement

		//
		// emit production tree node associated with any production of syntax rule jump-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_jump_statement_1:
					// emit syntax tree node associated with production
					// jump-statement: break-statement

					s += m_break_statement.Emit (depth - 1);
				break;
				case production_kind.g_jump_statement_2:
					// emit syntax tree node associated with production
					// jump-statement: continue-statement

					s += m_continue_statement.Emit (depth - 1);
				break;
				case production_kind.g_jump_statement_3:
					// emit syntax tree node associated with production
					// jump-statement: goto-statement

					s += m_goto_statement.Emit (depth - 1);
				break;
				case production_kind.g_jump_statement_4:
					// emit syntax tree node associated with production
					// jump-statement: return-statement

					s += m_return_statement.Emit (depth - 1);
				break;
				case production_kind.g_jump_statement_5:
					// emit syntax tree node associated with production
					// jump-statement: throw-statement

					s += m_throw_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule jump-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "jump_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_jump_statement_1:
					// emit syntax tree node associated with production
					// jump-statement: break-statement

					s += m_break_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_jump_statement_2:
					// emit syntax tree node associated with production
					// jump-statement: continue-statement

					s += m_continue_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_jump_statement_3:
					// emit syntax tree node associated with production
					// jump-statement: goto-statement

					s += m_goto_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_jump_statement_4:
					// emit syntax tree node associated with production
					// jump-statement: return-statement

					s += m_return_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_jump_statement_5:
					// emit syntax tree node associated with production
					// jump-statement: throw-statement

					s += m_throw_statement.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule jump-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule jump-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			jump_statement.production_kind kind = (jump_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case jump_statement.production_kind.g_jump_statement_1:
					// traverse syntax tree node associated with production
					// jump-statement: break-statement

						m_break_statement.Visit (visitor, appData);
				break;
				case jump_statement.production_kind.g_jump_statement_2:
					// traverse syntax tree node associated with production
					// jump-statement: continue-statement

						m_continue_statement.Visit (visitor, appData);
				break;
				case jump_statement.production_kind.g_jump_statement_3:
					// traverse syntax tree node associated with production
					// jump-statement: goto-statement

						m_goto_statement.Visit (visitor, appData);
				break;
				case jump_statement.production_kind.g_jump_statement_4:
					// traverse syntax tree node associated with production
					// jump-statement: return-statement

						m_return_statement.Visit (visitor, appData);
				break;
				case jump_statement.production_kind.g_jump_statement_5:
					// traverse syntax tree node associated with production
					// jump-statement: throw-statement

						m_throw_statement.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_break_statement?.reparent (this);
			m_continue_statement?.reparent (this);
			m_goto_statement?.reparent (this);
			m_return_statement?.reparent (this);
			m_throw_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule jump-statement
		//

		public void _init ()
		{
			m_break_statement = null;
			m_continue_statement = null;
			m_goto_statement = null;
			m_return_statement = null;
			m_throw_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule jump-statement

		// counter of all nodes associated with syntax rule jump-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule jump-statement
		[DataMember (Name = "m_break_statement")] public break_statement m_break_statement { get; private set; }
		[DataMember (Name = "m_continue_statement")] public continue_statement m_continue_statement { get; private set; }
		[DataMember (Name = "m_goto_statement")] public goto_statement m_goto_statement { get; private set; }
		[DataMember (Name = "m_return_statement")] public return_statement m_return_statement { get; private set; }
		[DataMember (Name = "m_throw_statement")] public throw_statement m_throw_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule jump-statement

		// delegate function (callback) prototype associated with syntax rule jump-statement
		public delegate bool jump_statement_Callback (SyntaxTreeCallbackReason reason, jump_statement.production_kind kind, jump_statement p_jump_statement);

		// event associated with syntax rule jump-statement
		public event jump_statement_Callback jump_statement_Event;

		// event trigger associated with syntax rule jump-statement
		public bool Raise_jump_statement_Event (SyntaxTreeCallbackReason reason, jump_statement.production_kind kind, jump_statement p_jump_statement)
		{
			bool? status = jump_statement_Event?.Invoke (reason, kind, p_jump_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule jump-statement
		//
		// traverse syntax tree node associated with any production of syntax rule jump-statement
		//

		public void Traverse (jump_statement p_jump_statement)
		{
			if (p_jump_statement.isLocked())
				return;
			p_jump_statement.dolock();
			jump_statement.production_kind kind = (jump_statement.production_kind) p_jump_statement.kind;
			p_jump_statement.turn_reset ();
			if (Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_jump_statement))
			switch (kind)
			{
				case jump_statement.production_kind.g_jump_statement_1:
					// traverse syntax tree node associated with production
					// jump-statement: break-statement

					if (Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement))
						Traverse (p_jump_statement.m_break_statement);
					p_jump_statement.turn_inc ();
					Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement);
				break;
				case jump_statement.production_kind.g_jump_statement_2:
					// traverse syntax tree node associated with production
					// jump-statement: continue-statement

					if (Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement))
						Traverse (p_jump_statement.m_continue_statement);
					p_jump_statement.turn_inc ();
					Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement);
				break;
				case jump_statement.production_kind.g_jump_statement_3:
					// traverse syntax tree node associated with production
					// jump-statement: goto-statement

					if (Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement))
						Traverse (p_jump_statement.m_goto_statement);
					p_jump_statement.turn_inc ();
					Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement);
				break;
				case jump_statement.production_kind.g_jump_statement_4:
					// traverse syntax tree node associated with production
					// jump-statement: return-statement

					if (Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement))
						Traverse (p_jump_statement.m_return_statement);
					p_jump_statement.turn_inc ();
					Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement);
				break;
				case jump_statement.production_kind.g_jump_statement_5:
					// traverse syntax tree node associated with production
					// jump-statement: throw-statement

					if (Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement))
						Traverse (p_jump_statement.m_throw_statement);
					p_jump_statement.turn_inc ();
					Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_jump_statement);
				break;
			}
			Raise_jump_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_jump_statement);
			p_jump_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule jump-statement
		//

		public void TraverseCommon (jump_statement p_jump_statement)
		{
			jump_statement.production_kind kind = (jump_statement.production_kind) p_jump_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_jump_statement))
			switch (kind)
			{
				case jump_statement.production_kind.g_jump_statement_1:
					// traverse syntax tree node associated with production
					// jump-statement: break-statement

						TraverseCommon (p_jump_statement.m_break_statement);
				break;
				case jump_statement.production_kind.g_jump_statement_2:
					// traverse syntax tree node associated with production
					// jump-statement: continue-statement

						TraverseCommon (p_jump_statement.m_continue_statement);
				break;
				case jump_statement.production_kind.g_jump_statement_3:
					// traverse syntax tree node associated with production
					// jump-statement: goto-statement

						TraverseCommon (p_jump_statement.m_goto_statement);
				break;
				case jump_statement.production_kind.g_jump_statement_4:
					// traverse syntax tree node associated with production
					// jump-statement: return-statement

						TraverseCommon (p_jump_statement.m_return_statement);
				break;
				case jump_statement.production_kind.g_jump_statement_5:
					// traverse syntax tree node associated with production
					// jump-statement: throw-statement

						TraverseCommon (p_jump_statement.m_throw_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_jump_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule jump-statement

		//
		// create syntax tree node associated with production
		// jump-statement: break-statement

		//

		public jump_statement jump_statement_1 (break_statement p_break_statement)
		{
			jump_statement p_jump_statement_ref = new jump_statement(p_break_statement);
			p_break_statement.parent = p_jump_statement_ref;
			Raise_jump_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, jump_statement.production_kind.g_jump_statement_1, p_jump_statement_ref);
			return p_jump_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// jump-statement: continue-statement

		//

		public jump_statement jump_statement_2 (continue_statement p_continue_statement)
		{
			jump_statement p_jump_statement_ref = new jump_statement(p_continue_statement);
			p_continue_statement.parent = p_jump_statement_ref;
			Raise_jump_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, jump_statement.production_kind.g_jump_statement_2, p_jump_statement_ref);
			return p_jump_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// jump-statement: goto-statement

		//

		public jump_statement jump_statement_3 (goto_statement p_goto_statement)
		{
			jump_statement p_jump_statement_ref = new jump_statement(p_goto_statement);
			p_goto_statement.parent = p_jump_statement_ref;
			Raise_jump_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, jump_statement.production_kind.g_jump_statement_3, p_jump_statement_ref);
			return p_jump_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// jump-statement: return-statement

		//

		public jump_statement jump_statement_4 (return_statement p_return_statement)
		{
			jump_statement p_jump_statement_ref = new jump_statement(p_return_statement);
			p_return_statement.parent = p_jump_statement_ref;
			Raise_jump_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, jump_statement.production_kind.g_jump_statement_4, p_jump_statement_ref);
			return p_jump_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// jump-statement: throw-statement

		//

		public jump_statement jump_statement_5 (throw_statement p_throw_statement)
		{
			jump_statement p_jump_statement_ref = new jump_statement(p_throw_statement);
			p_throw_statement.parent = p_jump_statement_ref;
			Raise_jump_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, jump_statement.production_kind.g_jump_statement_5, p_jump_statement_ref);
			return p_jump_statement_ref;
		}
		#endregion
	};
}
