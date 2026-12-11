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
	// class associated with syntax rule block
	//

	[DataContract]
	public class	block : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule block
		public enum production_kind : ushort	// enumerated production(s) of syntax rule block
		{
			g_block_1 = 1,	// '{' statement-list-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule block

		// markers associated with production: block -> '{' statement-list-optional '}'

		public enum production_marker_1 : ushort
		{
			m_statement_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule block

		// Constructor declaration(s) associated with production(s) of syntax rule block

		//
		// Constructor associated with the following production(s)
		// block -> '{' statement-list-optional '}'

		//

		public block (SyntaxTreeToken p_token, statement_list_optional p_statement_list_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._block_ID, (uint) production_kind.g_block_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lcb = p_token;
			children[1] = m_statement_list_optional = p_statement_list_optional;
			children[2] = m_rcb = p_token_1;
		}

		public block () { }

		// Copy constructor

		public block (block p_block) : base (p_block.id, p_block.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_block.appInfo;
			switch ((production_kind) p_block.kind)
			{
				case production_kind.g_block_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lcb = (p_block.m_lcb != null) ? new SyntaxTreeToken (p_block.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_statement_list_optional = (p_block.m_statement_list_optional != null) ? new statement_list_optional (p_block.m_statement_list_optional) : null) != null) m_statement_list_optional.parent = this;
					if ((children [2] = m_rcb = (p_block.m_rcb != null) ? new SyntaxTreeToken (p_block.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "block" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new block (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_statement_list_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule block

		// Content changing function(s) associated with production(s) of syntax rule block

		//
		// Content changing function associated with following production(s)
		// block -> '{' statement-list-optional '}'

		//

		public void change(SyntaxTreeToken p_token, statement_list_optional p_statement_list_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_block_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lcb = p_token;
			children [1] = m_statement_list_optional = p_statement_list_optional;
			children [2] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule block
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_statement_list_optional != null) && m_statement_list_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule block

		//
		// emit production tree node associated with any production of syntax rule block
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_block_1:
					// emit syntax tree node associated with production
					// block: '{' statement-list-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_statement_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule block
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "block (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_block_1:
					// emit syntax tree node associated with production
					// block: '{' statement-list-optional '}'

					s += "lcb";
					s += ' ';
					s += m_statement_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule block

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule block with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			block.production_kind kind = (block.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case block.production_kind.g_block_1:
					// traverse syntax tree node associated with production
					// block: '{' statement-list-optional '}'

						m_lcb.Visit (visitor, appData);
						m_statement_list_optional.Visit (visitor, appData);
						m_rcb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lcb?.reparent (this);
			m_statement_list_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule block
		//

		public void _init ()
		{
			m_lcb = null;
			m_statement_list_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule block

		// counter of all nodes associated with syntax rule block
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule block
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_statement_list_optional")] public statement_list_optional m_statement_list_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule block

		// delegate function (callback) prototype associated with syntax rule block
		public delegate bool block_Callback (SyntaxTreeCallbackReason reason, block.production_kind kind, block p_block);

		// event associated with syntax rule block
		public event block_Callback block_Event;

		// event trigger associated with syntax rule block
		public bool Raise_block_Event (SyntaxTreeCallbackReason reason, block.production_kind kind, block p_block)
		{
			bool? status = block_Event?.Invoke (reason, kind, p_block);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule block
		//
		// traverse syntax tree node associated with any production of syntax rule block
		//

		public void Traverse (block p_block)
		{
			if (p_block.isLocked())
				return;
			p_block.dolock();
			block.production_kind kind = (block.production_kind) p_block.kind;
			p_block.turn_reset ();
			if (Raise_block_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_block))
			switch (kind)
			{
				case block.production_kind.g_block_1:
					// traverse syntax tree node associated with production
					// block: '{' statement-list-optional '}'

					if (Raise_block_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_block))
						Traverse (p_block.m_statement_list_optional);
					p_block.turn_inc ();
					Raise_block_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_block);
				break;
			}
			Raise_block_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_block);
			p_block.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule block
		//

		public void TraverseCommon (block p_block)
		{
			block.production_kind kind = (block.production_kind) p_block.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_block))
			switch (kind)
			{
				case block.production_kind.g_block_1:
					// traverse syntax tree node associated with production
					// block: '{' statement-list-optional '}'

						TraverseCommon (p_block.m_lcb);
						TraverseCommon (p_block.m_statement_list_optional);
						TraverseCommon (p_block.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_block);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule block

		//
		// create syntax tree node associated with production
		// block: '{' statement-list-optional '}'

		//

		public block block_1 (SyntaxTreeToken p_token, statement_list_optional p_statement_list_optional, SyntaxTreeToken p_token_1)
		{
			block p_block_ref = new block(p_token, p_statement_list_optional, p_token_1);
			p_token.parent = p_block_ref;
			p_statement_list_optional.parent = p_block_ref;
			p_token_1.parent = p_block_ref;
			Raise_block_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, block.production_kind.g_block_1, p_block_ref);
			return p_block_ref;
		}
		#endregion
	};
}
