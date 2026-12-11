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
	// class associated with syntax rule checked-statement
	//

	[DataContract]
	public class	checked_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule checked-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule checked-statement
		{
			g_checked_statement_1 = 1,	// checked block

		};
		#endregion
		#region production markers associated with the syntax rule checked-statement

		// markers associated with production: checked-statement -> checked block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule checked-statement

		// Constructor declaration(s) associated with production(s) of syntax rule checked-statement

		//
		// Constructor associated with the following production(s)
		// checked-statement -> checked block

		//

		public checked_statement (SyntaxTreeToken p_token, block p_block) : base ((uint) ProductionID._checked_statement_ID, (uint) production_kind.g_checked_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_checked = p_token;
			children[1] = m_block = p_block;
		}

		public checked_statement () { }

		// Copy constructor

		public checked_statement (checked_statement p_checked_statement) : base (p_checked_statement.id, p_checked_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_checked_statement.appInfo;
			switch ((production_kind) p_checked_statement.kind)
			{
				case production_kind.g_checked_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_checked = (p_checked_statement.m_checked != null) ? new SyntaxTreeToken (p_checked_statement.m_checked) : null) != null) m_checked.parent = this;
					if ((children [1] = m_block = (p_checked_statement.m_block != null) ? new block (p_checked_statement.m_block) : null) != null) m_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "checked_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new checked_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_checked?.Dispose ();
			m_block?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule checked-statement

		// Content changing function(s) associated with production(s) of syntax rule checked-statement

		//
		// Content changing function associated with following production(s)
		// checked-statement -> checked block

		//

		public void change(SyntaxTreeToken p_token, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_checked_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_checked = p_token;
			children [1] = m_block = p_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule checked-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_checked != null) && m_checked.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule checked-statement

		//
		// emit production tree node associated with any production of syntax rule checked-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_checked_statement_1:
					// emit syntax tree node associated with production
					// checked-statement: checked block

					s += m_checked.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule checked-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "checked_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_checked_statement_1:
					// emit syntax tree node associated with production
					// checked-statement: checked block

					s += "checked";
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule checked-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule checked-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			checked_statement.production_kind kind = (checked_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case checked_statement.production_kind.g_checked_statement_1:
					// traverse syntax tree node associated with production
					// checked-statement: checked block

						m_checked.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_checked?.reparent (this);
			m_block?.reparent (this);
		}

		//
		// initialize object associated with syntax rule checked-statement
		//

		public void _init ()
		{
			m_checked = null;
			m_block = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule checked-statement

		// counter of all nodes associated with syntax rule checked-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule checked-statement
		[DataMember (Name = "m_checked")] public SyntaxTreeToken m_checked { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule checked-statement

		// delegate function (callback) prototype associated with syntax rule checked-statement
		public delegate bool checked_statement_Callback (SyntaxTreeCallbackReason reason, checked_statement.production_kind kind, checked_statement p_checked_statement);

		// event associated with syntax rule checked-statement
		public event checked_statement_Callback checked_statement_Event;

		// event trigger associated with syntax rule checked-statement
		public bool Raise_checked_statement_Event (SyntaxTreeCallbackReason reason, checked_statement.production_kind kind, checked_statement p_checked_statement)
		{
			bool? status = checked_statement_Event?.Invoke (reason, kind, p_checked_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule checked-statement
		//
		// traverse syntax tree node associated with any production of syntax rule checked-statement
		//

		public void Traverse (checked_statement p_checked_statement)
		{
			if (p_checked_statement.isLocked())
				return;
			p_checked_statement.dolock();
			checked_statement.production_kind kind = (checked_statement.production_kind) p_checked_statement.kind;
			p_checked_statement.turn_reset ();
			if (Raise_checked_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_checked_statement))
			switch (kind)
			{
				case checked_statement.production_kind.g_checked_statement_1:
					// traverse syntax tree node associated with production
					// checked-statement: checked block

					if (Raise_checked_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_checked_statement))
						Traverse (p_checked_statement.m_block);
					p_checked_statement.turn_inc ();
					Raise_checked_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_checked_statement);
				break;
			}
			Raise_checked_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_checked_statement);
			p_checked_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule checked-statement
		//

		public void TraverseCommon (checked_statement p_checked_statement)
		{
			checked_statement.production_kind kind = (checked_statement.production_kind) p_checked_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_checked_statement))
			switch (kind)
			{
				case checked_statement.production_kind.g_checked_statement_1:
					// traverse syntax tree node associated with production
					// checked-statement: checked block

						TraverseCommon (p_checked_statement.m_checked);
						TraverseCommon (p_checked_statement.m_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_checked_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule checked-statement

		//
		// create syntax tree node associated with production
		// checked-statement: checked block

		//

		public checked_statement checked_statement_1 (SyntaxTreeToken p_token, block p_block)
		{
			checked_statement p_checked_statement_ref = new checked_statement(p_token, p_block);
			p_token.parent = p_checked_statement_ref;
			p_block.parent = p_checked_statement_ref;
			Raise_checked_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, checked_statement.production_kind.g_checked_statement_1, p_checked_statement_ref);
			return p_checked_statement_ref;
		}
		#endregion
	};
}
