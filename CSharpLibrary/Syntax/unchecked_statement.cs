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
	// class associated with syntax rule unchecked-statement
	//

	[DataContract]
	public class	unchecked_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unchecked-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unchecked-statement
		{
			g_unchecked_statement_1 = 1,	// unchecked block

		};
		#endregion
		#region production markers associated with the syntax rule unchecked-statement

		// markers associated with production: unchecked-statement -> unchecked block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unchecked-statement

		// Constructor declaration(s) associated with production(s) of syntax rule unchecked-statement

		//
		// Constructor associated with the following production(s)
		// unchecked-statement -> unchecked block

		//

		public unchecked_statement (SyntaxTreeToken p_token, block p_block) : base ((uint) ProductionID._unchecked_statement_ID, (uint) production_kind.g_unchecked_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_unchecked = p_token;
			children[1] = m_block = p_block;
		}

		public unchecked_statement () { }

		// Copy constructor

		public unchecked_statement (unchecked_statement p_unchecked_statement) : base (p_unchecked_statement.id, p_unchecked_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unchecked_statement.appInfo;
			switch ((production_kind) p_unchecked_statement.kind)
			{
				case production_kind.g_unchecked_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_unchecked = (p_unchecked_statement.m_unchecked != null) ? new SyntaxTreeToken (p_unchecked_statement.m_unchecked) : null) != null) m_unchecked.parent = this;
					if ((children [1] = m_block = (p_unchecked_statement.m_block != null) ? new block (p_unchecked_statement.m_block) : null) != null) m_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unchecked_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unchecked_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unchecked?.Dispose ();
			m_block?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unchecked-statement

		// Content changing function(s) associated with production(s) of syntax rule unchecked-statement

		//
		// Content changing function associated with following production(s)
		// unchecked-statement -> unchecked block

		//

		public void change(SyntaxTreeToken p_token, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_unchecked_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_unchecked = p_token;
			children [1] = m_block = p_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unchecked-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unchecked != null) && m_unchecked.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unchecked-statement

		//
		// emit production tree node associated with any production of syntax rule unchecked-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unchecked_statement_1:
					// emit syntax tree node associated with production
					// unchecked-statement: unchecked block

					s += m_unchecked.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule unchecked-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unchecked_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unchecked_statement_1:
					// emit syntax tree node associated with production
					// unchecked-statement: unchecked block

					s += "unchecked";
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unchecked-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unchecked-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unchecked_statement.production_kind kind = (unchecked_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unchecked_statement.production_kind.g_unchecked_statement_1:
					// traverse syntax tree node associated with production
					// unchecked-statement: unchecked block

						m_unchecked.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unchecked?.reparent (this);
			m_block?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unchecked-statement
		//

		public void _init ()
		{
			m_unchecked = null;
			m_block = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unchecked-statement

		// counter of all nodes associated with syntax rule unchecked-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unchecked-statement
		[DataMember (Name = "m_unchecked")] public SyntaxTreeToken m_unchecked { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unchecked-statement

		// delegate function (callback) prototype associated with syntax rule unchecked-statement
		public delegate bool unchecked_statement_Callback (SyntaxTreeCallbackReason reason, unchecked_statement.production_kind kind, unchecked_statement p_unchecked_statement);

		// event associated with syntax rule unchecked-statement
		public event unchecked_statement_Callback unchecked_statement_Event;

		// event trigger associated with syntax rule unchecked-statement
		public bool Raise_unchecked_statement_Event (SyntaxTreeCallbackReason reason, unchecked_statement.production_kind kind, unchecked_statement p_unchecked_statement)
		{
			bool? status = unchecked_statement_Event?.Invoke (reason, kind, p_unchecked_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unchecked-statement
		//
		// traverse syntax tree node associated with any production of syntax rule unchecked-statement
		//

		public void Traverse (unchecked_statement p_unchecked_statement)
		{
			if (p_unchecked_statement.isLocked())
				return;
			p_unchecked_statement.dolock();
			unchecked_statement.production_kind kind = (unchecked_statement.production_kind) p_unchecked_statement.kind;
			p_unchecked_statement.turn_reset ();
			if (Raise_unchecked_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unchecked_statement))
			switch (kind)
			{
				case unchecked_statement.production_kind.g_unchecked_statement_1:
					// traverse syntax tree node associated with production
					// unchecked-statement: unchecked block

					if (Raise_unchecked_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unchecked_statement))
						Traverse (p_unchecked_statement.m_block);
					p_unchecked_statement.turn_inc ();
					Raise_unchecked_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unchecked_statement);
				break;
			}
			Raise_unchecked_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unchecked_statement);
			p_unchecked_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unchecked-statement
		//

		public void TraverseCommon (unchecked_statement p_unchecked_statement)
		{
			unchecked_statement.production_kind kind = (unchecked_statement.production_kind) p_unchecked_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unchecked_statement))
			switch (kind)
			{
				case unchecked_statement.production_kind.g_unchecked_statement_1:
					// traverse syntax tree node associated with production
					// unchecked-statement: unchecked block

						TraverseCommon (p_unchecked_statement.m_unchecked);
						TraverseCommon (p_unchecked_statement.m_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unchecked_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unchecked-statement

		//
		// create syntax tree node associated with production
		// unchecked-statement: unchecked block

		//

		public unchecked_statement unchecked_statement_1 (SyntaxTreeToken p_token, block p_block)
		{
			unchecked_statement p_unchecked_statement_ref = new unchecked_statement(p_token, p_block);
			p_token.parent = p_unchecked_statement_ref;
			p_block.parent = p_unchecked_statement_ref;
			Raise_unchecked_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unchecked_statement.production_kind.g_unchecked_statement_1, p_unchecked_statement_ref);
			return p_unchecked_statement_ref;
		}
		#endregion
	};
}
