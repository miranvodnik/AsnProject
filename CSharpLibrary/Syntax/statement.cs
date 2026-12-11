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
	// class associated with syntax rule statement
	//

	[DataContract]
	public class	statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule statement
		{
			g_statement_1 = 1,	// labeled-statement

			g_statement_2 = 2,	// declaration-statement

			g_statement_3 = 3,	// embedded-statement

		};
		#endregion
		#region production markers associated with the syntax rule statement

		// markers associated with production: statement -> labeled-statement

		public enum production_marker_1 : ushort
		{
			m_labeled_statement,
			final
		};

		// markers associated with production: statement -> declaration-statement

		public enum production_marker_2 : ushort
		{
			m_declaration_statement,
			final
		};

		// markers associated with production: statement -> embedded-statement

		public enum production_marker_3 : ushort
		{
			m_embedded_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule statement

		// Constructor declaration(s) associated with production(s) of syntax rule statement

		//
		// Constructor associated with the following production(s)
		// statement -> labeled-statement

		//

		public statement (labeled_statement p_labeled_statement) : base ((uint) ProductionID._statement_ID, (uint) production_kind.g_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_labeled_statement = p_labeled_statement;
		}

		//
		// Constructor associated with the following production(s)
		// statement -> declaration-statement

		//

		public statement (declaration_statement p_declaration_statement) : base ((uint) ProductionID._statement_ID, (uint) production_kind.g_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_declaration_statement = p_declaration_statement;
		}

		//
		// Constructor associated with the following production(s)
		// statement -> embedded-statement

		//

		public statement (embedded_statement p_embedded_statement) : base ((uint) ProductionID._statement_ID, (uint) production_kind.g_statement_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_embedded_statement = p_embedded_statement;
		}

		public statement () { }

		// Copy constructor

		public statement (statement p_statement) : base (p_statement.id, p_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_statement.appInfo;
			switch ((production_kind) p_statement.kind)
			{
				case production_kind.g_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_labeled_statement = (p_statement.m_labeled_statement != null) ? new labeled_statement (p_statement.m_labeled_statement) : null) != null) m_labeled_statement.parent = this;
					break;
				case production_kind.g_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_declaration_statement = (p_statement.m_declaration_statement != null) ? new declaration_statement (p_statement.m_declaration_statement) : null) != null) m_declaration_statement.parent = this;
					break;
				case production_kind.g_statement_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_embedded_statement = (p_statement.m_embedded_statement != null) ? new embedded_statement (p_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_labeled_statement?.Dispose ();
			m_declaration_statement?.Dispose ();
			m_embedded_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule statement

		// Content changing function(s) associated with production(s) of syntax rule statement

		//
		// Content changing function associated with following production(s)
		// statement -> labeled-statement

		//

		public void change(labeled_statement p_labeled_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_labeled_statement = p_labeled_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement -> declaration-statement

		//

		public void change(declaration_statement p_declaration_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_declaration_statement = p_declaration_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement -> embedded-statement

		//

		public void change(embedded_statement p_embedded_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_embedded_statement = p_embedded_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_labeled_statement != null) && m_labeled_statement.checkInclusion (element) ||
				(m_declaration_statement != null) && m_declaration_statement.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule statement

		//
		// emit production tree node associated with any production of syntax rule statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_statement_1:
					// emit syntax tree node associated with production
					// statement: labeled-statement

					s += m_labeled_statement.Emit (depth - 1);
				break;
				case production_kind.g_statement_2:
					// emit syntax tree node associated with production
					// statement: declaration-statement

					s += m_declaration_statement.Emit (depth - 1);
				break;
				case production_kind.g_statement_3:
					// emit syntax tree node associated with production
					// statement: embedded-statement

					s += m_embedded_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_statement_1:
					// emit syntax tree node associated with production
					// statement: labeled-statement

					s += m_labeled_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_2:
					// emit syntax tree node associated with production
					// statement: declaration-statement

					s += m_declaration_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_3:
					// emit syntax tree node associated with production
					// statement: embedded-statement

					s += m_embedded_statement.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			statement.production_kind kind = (statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case statement.production_kind.g_statement_1:
					// traverse syntax tree node associated with production
					// statement: labeled-statement

						m_labeled_statement.Visit (visitor, appData);
				break;
				case statement.production_kind.g_statement_2:
					// traverse syntax tree node associated with production
					// statement: declaration-statement

						m_declaration_statement.Visit (visitor, appData);
				break;
				case statement.production_kind.g_statement_3:
					// traverse syntax tree node associated with production
					// statement: embedded-statement

						m_embedded_statement.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_labeled_statement?.reparent (this);
			m_declaration_statement?.reparent (this);
			m_embedded_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule statement
		//

		public void _init ()
		{
			m_labeled_statement = null;
			m_declaration_statement = null;
			m_embedded_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule statement

		// counter of all nodes associated with syntax rule statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule statement
		[DataMember (Name = "m_labeled_statement")] public labeled_statement m_labeled_statement { get; private set; }
		[DataMember (Name = "m_declaration_statement")] public declaration_statement m_declaration_statement { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule statement

		// delegate function (callback) prototype associated with syntax rule statement
		public delegate bool statement_Callback (SyntaxTreeCallbackReason reason, statement.production_kind kind, statement p_statement);

		// event associated with syntax rule statement
		public event statement_Callback statement_Event;

		// event trigger associated with syntax rule statement
		public bool Raise_statement_Event (SyntaxTreeCallbackReason reason, statement.production_kind kind, statement p_statement)
		{
			bool? status = statement_Event?.Invoke (reason, kind, p_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule statement
		//
		// traverse syntax tree node associated with any production of syntax rule statement
		//

		public void Traverse (statement p_statement)
		{
			if (p_statement.isLocked())
				return;
			p_statement.dolock();
			statement.production_kind kind = (statement.production_kind) p_statement.kind;
			p_statement.turn_reset ();
			if (Raise_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_statement))
			switch (kind)
			{
				case statement.production_kind.g_statement_1:
					// traverse syntax tree node associated with production
					// statement: labeled-statement

					if (Raise_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement))
						Traverse (p_statement.m_labeled_statement);
					p_statement.turn_inc ();
					Raise_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement);
				break;
				case statement.production_kind.g_statement_2:
					// traverse syntax tree node associated with production
					// statement: declaration-statement

					if (Raise_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement))
						Traverse (p_statement.m_declaration_statement);
					p_statement.turn_inc ();
					Raise_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement);
				break;
				case statement.production_kind.g_statement_3:
					// traverse syntax tree node associated with production
					// statement: embedded-statement

					if (Raise_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement))
						Traverse (p_statement.m_embedded_statement);
					p_statement.turn_inc ();
					Raise_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement);
				break;
			}
			Raise_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_statement);
			p_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule statement
		//

		public void TraverseCommon (statement p_statement)
		{
			statement.production_kind kind = (statement.production_kind) p_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_statement))
			switch (kind)
			{
				case statement.production_kind.g_statement_1:
					// traverse syntax tree node associated with production
					// statement: labeled-statement

						TraverseCommon (p_statement.m_labeled_statement);
				break;
				case statement.production_kind.g_statement_2:
					// traverse syntax tree node associated with production
					// statement: declaration-statement

						TraverseCommon (p_statement.m_declaration_statement);
				break;
				case statement.production_kind.g_statement_3:
					// traverse syntax tree node associated with production
					// statement: embedded-statement

						TraverseCommon (p_statement.m_embedded_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule statement

		//
		// create syntax tree node associated with production
		// statement: labeled-statement

		//

		public statement statement_1 (labeled_statement p_labeled_statement)
		{
			statement p_statement_ref = new statement(p_labeled_statement);
			p_labeled_statement.parent = p_statement_ref;
			Raise_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement.production_kind.g_statement_1, p_statement_ref);
			return p_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// statement: declaration-statement

		//

		public statement statement_2 (declaration_statement p_declaration_statement)
		{
			statement p_statement_ref = new statement(p_declaration_statement);
			p_declaration_statement.parent = p_statement_ref;
			Raise_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement.production_kind.g_statement_2, p_statement_ref);
			return p_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// statement: embedded-statement

		//

		public statement statement_3 (embedded_statement p_embedded_statement)
		{
			statement p_statement_ref = new statement(p_embedded_statement);
			p_embedded_statement.parent = p_statement_ref;
			Raise_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement.production_kind.g_statement_3, p_statement_ref);
			return p_statement_ref;
		}
		#endregion
	};
}
