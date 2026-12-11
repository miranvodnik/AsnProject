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
	// class associated with syntax rule iteration-statement
	//

	[DataContract]
	public class	iteration_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule iteration-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule iteration-statement
		{
			g_iteration_statement_1 = 1,	// while-statement

			g_iteration_statement_2 = 2,	// do-statement

			g_iteration_statement_3 = 3,	// for-statement

			g_iteration_statement_4 = 4,	// foreach-statement

		};
		#endregion
		#region production markers associated with the syntax rule iteration-statement

		// markers associated with production: iteration-statement -> while-statement

		public enum production_marker_1 : ushort
		{
			m_while_statement,
			final
		};

		// markers associated with production: iteration-statement -> do-statement

		public enum production_marker_2 : ushort
		{
			m_do_statement,
			final
		};

		// markers associated with production: iteration-statement -> for-statement

		public enum production_marker_3 : ushort
		{
			m_for_statement,
			final
		};

		// markers associated with production: iteration-statement -> foreach-statement

		public enum production_marker_4 : ushort
		{
			m_foreach_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule iteration-statement

		// Constructor declaration(s) associated with production(s) of syntax rule iteration-statement

		//
		// Constructor associated with the following production(s)
		// iteration-statement -> while-statement

		//

		public iteration_statement (while_statement p_while_statement) : base ((uint) ProductionID._iteration_statement_ID, (uint) production_kind.g_iteration_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_while_statement = p_while_statement;
		}

		//
		// Constructor associated with the following production(s)
		// iteration-statement -> do-statement

		//

		public iteration_statement (do_statement p_do_statement) : base ((uint) ProductionID._iteration_statement_ID, (uint) production_kind.g_iteration_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_do_statement = p_do_statement;
		}

		//
		// Constructor associated with the following production(s)
		// iteration-statement -> for-statement

		//

		public iteration_statement (for_statement p_for_statement) : base ((uint) ProductionID._iteration_statement_ID, (uint) production_kind.g_iteration_statement_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_for_statement = p_for_statement;
		}

		//
		// Constructor associated with the following production(s)
		// iteration-statement -> foreach-statement

		//

		public iteration_statement (foreach_statement p_foreach_statement) : base ((uint) ProductionID._iteration_statement_ID, (uint) production_kind.g_iteration_statement_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_foreach_statement = p_foreach_statement;
		}

		public iteration_statement () { }

		// Copy constructor

		public iteration_statement (iteration_statement p_iteration_statement) : base (p_iteration_statement.id, p_iteration_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_iteration_statement.appInfo;
			switch ((production_kind) p_iteration_statement.kind)
			{
				case production_kind.g_iteration_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_while_statement = (p_iteration_statement.m_while_statement != null) ? new while_statement (p_iteration_statement.m_while_statement) : null) != null) m_while_statement.parent = this;
					break;
				case production_kind.g_iteration_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_do_statement = (p_iteration_statement.m_do_statement != null) ? new do_statement (p_iteration_statement.m_do_statement) : null) != null) m_do_statement.parent = this;
					break;
				case production_kind.g_iteration_statement_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_for_statement = (p_iteration_statement.m_for_statement != null) ? new for_statement (p_iteration_statement.m_for_statement) : null) != null) m_for_statement.parent = this;
					break;
				case production_kind.g_iteration_statement_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_foreach_statement = (p_iteration_statement.m_foreach_statement != null) ? new foreach_statement (p_iteration_statement.m_foreach_statement) : null) != null) m_foreach_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "iteration_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new iteration_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_while_statement?.Dispose ();
			m_do_statement?.Dispose ();
			m_for_statement?.Dispose ();
			m_foreach_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule iteration-statement

		// Content changing function(s) associated with production(s) of syntax rule iteration-statement

		//
		// Content changing function associated with following production(s)
		// iteration-statement -> while-statement

		//

		public void change(while_statement p_while_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_iteration_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_while_statement = p_while_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// iteration-statement -> do-statement

		//

		public void change(do_statement p_do_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_iteration_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_do_statement = p_do_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// iteration-statement -> for-statement

		//

		public void change(for_statement p_for_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_iteration_statement_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_for_statement = p_for_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// iteration-statement -> foreach-statement

		//

		public void change(foreach_statement p_foreach_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_iteration_statement_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_foreach_statement = p_foreach_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule iteration-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_while_statement != null) && m_while_statement.checkInclusion (element) ||
				(m_do_statement != null) && m_do_statement.checkInclusion (element) ||
				(m_for_statement != null) && m_for_statement.checkInclusion (element) ||
				(m_foreach_statement != null) && m_foreach_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule iteration-statement

		//
		// emit production tree node associated with any production of syntax rule iteration-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_iteration_statement_1:
					// emit syntax tree node associated with production
					// iteration-statement: while-statement

					s += m_while_statement.Emit (depth - 1);
				break;
				case production_kind.g_iteration_statement_2:
					// emit syntax tree node associated with production
					// iteration-statement: do-statement

					s += m_do_statement.Emit (depth - 1);
				break;
				case production_kind.g_iteration_statement_3:
					// emit syntax tree node associated with production
					// iteration-statement: for-statement

					s += m_for_statement.Emit (depth - 1);
				break;
				case production_kind.g_iteration_statement_4:
					// emit syntax tree node associated with production
					// iteration-statement: foreach-statement

					s += m_foreach_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule iteration-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "iteration_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_iteration_statement_1:
					// emit syntax tree node associated with production
					// iteration-statement: while-statement

					s += m_while_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_iteration_statement_2:
					// emit syntax tree node associated with production
					// iteration-statement: do-statement

					s += m_do_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_iteration_statement_3:
					// emit syntax tree node associated with production
					// iteration-statement: for-statement

					s += m_for_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_iteration_statement_4:
					// emit syntax tree node associated with production
					// iteration-statement: foreach-statement

					s += m_foreach_statement.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule iteration-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule iteration-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			iteration_statement.production_kind kind = (iteration_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case iteration_statement.production_kind.g_iteration_statement_1:
					// traverse syntax tree node associated with production
					// iteration-statement: while-statement

						m_while_statement.Visit (visitor, appData);
				break;
				case iteration_statement.production_kind.g_iteration_statement_2:
					// traverse syntax tree node associated with production
					// iteration-statement: do-statement

						m_do_statement.Visit (visitor, appData);
				break;
				case iteration_statement.production_kind.g_iteration_statement_3:
					// traverse syntax tree node associated with production
					// iteration-statement: for-statement

						m_for_statement.Visit (visitor, appData);
				break;
				case iteration_statement.production_kind.g_iteration_statement_4:
					// traverse syntax tree node associated with production
					// iteration-statement: foreach-statement

						m_foreach_statement.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_while_statement?.reparent (this);
			m_do_statement?.reparent (this);
			m_for_statement?.reparent (this);
			m_foreach_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule iteration-statement
		//

		public void _init ()
		{
			m_while_statement = null;
			m_do_statement = null;
			m_for_statement = null;
			m_foreach_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule iteration-statement

		// counter of all nodes associated with syntax rule iteration-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule iteration-statement
		[DataMember (Name = "m_while_statement")] public while_statement m_while_statement { get; private set; }
		[DataMember (Name = "m_do_statement")] public do_statement m_do_statement { get; private set; }
		[DataMember (Name = "m_for_statement")] public for_statement m_for_statement { get; private set; }
		[DataMember (Name = "m_foreach_statement")] public foreach_statement m_foreach_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule iteration-statement

		// delegate function (callback) prototype associated with syntax rule iteration-statement
		public delegate bool iteration_statement_Callback (SyntaxTreeCallbackReason reason, iteration_statement.production_kind kind, iteration_statement p_iteration_statement);

		// event associated with syntax rule iteration-statement
		public event iteration_statement_Callback iteration_statement_Event;

		// event trigger associated with syntax rule iteration-statement
		public bool Raise_iteration_statement_Event (SyntaxTreeCallbackReason reason, iteration_statement.production_kind kind, iteration_statement p_iteration_statement)
		{
			bool? status = iteration_statement_Event?.Invoke (reason, kind, p_iteration_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule iteration-statement
		//
		// traverse syntax tree node associated with any production of syntax rule iteration-statement
		//

		public void Traverse (iteration_statement p_iteration_statement)
		{
			if (p_iteration_statement.isLocked())
				return;
			p_iteration_statement.dolock();
			iteration_statement.production_kind kind = (iteration_statement.production_kind) p_iteration_statement.kind;
			p_iteration_statement.turn_reset ();
			if (Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_iteration_statement))
			switch (kind)
			{
				case iteration_statement.production_kind.g_iteration_statement_1:
					// traverse syntax tree node associated with production
					// iteration-statement: while-statement

					if (Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_iteration_statement))
						Traverse (p_iteration_statement.m_while_statement);
					p_iteration_statement.turn_inc ();
					Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_iteration_statement);
				break;
				case iteration_statement.production_kind.g_iteration_statement_2:
					// traverse syntax tree node associated with production
					// iteration-statement: do-statement

					if (Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_iteration_statement))
						Traverse (p_iteration_statement.m_do_statement);
					p_iteration_statement.turn_inc ();
					Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_iteration_statement);
				break;
				case iteration_statement.production_kind.g_iteration_statement_3:
					// traverse syntax tree node associated with production
					// iteration-statement: for-statement

					if (Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_iteration_statement))
						Traverse (p_iteration_statement.m_for_statement);
					p_iteration_statement.turn_inc ();
					Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_iteration_statement);
				break;
				case iteration_statement.production_kind.g_iteration_statement_4:
					// traverse syntax tree node associated with production
					// iteration-statement: foreach-statement

					if (Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_iteration_statement))
						Traverse (p_iteration_statement.m_foreach_statement);
					p_iteration_statement.turn_inc ();
					Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_iteration_statement);
				break;
			}
			Raise_iteration_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_iteration_statement);
			p_iteration_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule iteration-statement
		//

		public void TraverseCommon (iteration_statement p_iteration_statement)
		{
			iteration_statement.production_kind kind = (iteration_statement.production_kind) p_iteration_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_iteration_statement))
			switch (kind)
			{
				case iteration_statement.production_kind.g_iteration_statement_1:
					// traverse syntax tree node associated with production
					// iteration-statement: while-statement

						TraverseCommon (p_iteration_statement.m_while_statement);
				break;
				case iteration_statement.production_kind.g_iteration_statement_2:
					// traverse syntax tree node associated with production
					// iteration-statement: do-statement

						TraverseCommon (p_iteration_statement.m_do_statement);
				break;
				case iteration_statement.production_kind.g_iteration_statement_3:
					// traverse syntax tree node associated with production
					// iteration-statement: for-statement

						TraverseCommon (p_iteration_statement.m_for_statement);
				break;
				case iteration_statement.production_kind.g_iteration_statement_4:
					// traverse syntax tree node associated with production
					// iteration-statement: foreach-statement

						TraverseCommon (p_iteration_statement.m_foreach_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_iteration_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule iteration-statement

		//
		// create syntax tree node associated with production
		// iteration-statement: while-statement

		//

		public iteration_statement iteration_statement_1 (while_statement p_while_statement)
		{
			iteration_statement p_iteration_statement_ref = new iteration_statement(p_while_statement);
			p_while_statement.parent = p_iteration_statement_ref;
			Raise_iteration_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, iteration_statement.production_kind.g_iteration_statement_1, p_iteration_statement_ref);
			return p_iteration_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// iteration-statement: do-statement

		//

		public iteration_statement iteration_statement_2 (do_statement p_do_statement)
		{
			iteration_statement p_iteration_statement_ref = new iteration_statement(p_do_statement);
			p_do_statement.parent = p_iteration_statement_ref;
			Raise_iteration_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, iteration_statement.production_kind.g_iteration_statement_2, p_iteration_statement_ref);
			return p_iteration_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// iteration-statement: for-statement

		//

		public iteration_statement iteration_statement_3 (for_statement p_for_statement)
		{
			iteration_statement p_iteration_statement_ref = new iteration_statement(p_for_statement);
			p_for_statement.parent = p_iteration_statement_ref;
			Raise_iteration_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, iteration_statement.production_kind.g_iteration_statement_3, p_iteration_statement_ref);
			return p_iteration_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// iteration-statement: foreach-statement

		//

		public iteration_statement iteration_statement_4 (foreach_statement p_foreach_statement)
		{
			iteration_statement p_iteration_statement_ref = new iteration_statement(p_foreach_statement);
			p_foreach_statement.parent = p_iteration_statement_ref;
			Raise_iteration_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, iteration_statement.production_kind.g_iteration_statement_4, p_iteration_statement_ref);
			return p_iteration_statement_ref;
		}
		#endregion
	};
}
