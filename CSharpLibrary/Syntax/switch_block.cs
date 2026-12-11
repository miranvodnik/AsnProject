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
	// class associated with syntax rule switch-block
	//

	[DataContract]
	public class	switch_block : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule switch-block
		public enum production_kind : ushort	// enumerated production(s) of syntax rule switch-block
		{
			g_switch_block_1 = 1,	// '{' switch-sections-optional '}'

		};
		#endregion
		#region production markers associated with the syntax rule switch-block

		// markers associated with production: switch-block -> '{' switch-sections-optional '}'

		public enum production_marker_1 : ushort
		{
			m_switch_sections_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule switch-block

		// Constructor declaration(s) associated with production(s) of syntax rule switch-block

		//
		// Constructor associated with the following production(s)
		// switch-block -> '{' switch-sections-optional '}'

		//

		public switch_block (SyntaxTreeToken p_token, switch_sections_optional p_switch_sections_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._switch_block_ID, (uint) production_kind.g_switch_block_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lcb = p_token;
			children[1] = m_switch_sections_optional = p_switch_sections_optional;
			children[2] = m_rcb = p_token_1;
		}

		public switch_block () { }

		// Copy constructor

		public switch_block (switch_block p_switch_block) : base (p_switch_block.id, p_switch_block.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_switch_block.appInfo;
			switch ((production_kind) p_switch_block.kind)
			{
				case production_kind.g_switch_block_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lcb = (p_switch_block.m_lcb != null) ? new SyntaxTreeToken (p_switch_block.m_lcb) : null) != null) m_lcb.parent = this;
					if ((children [1] = m_switch_sections_optional = (p_switch_block.m_switch_sections_optional != null) ? new switch_sections_optional (p_switch_block.m_switch_sections_optional) : null) != null) m_switch_sections_optional.parent = this;
					if ((children [2] = m_rcb = (p_switch_block.m_rcb != null) ? new SyntaxTreeToken (p_switch_block.m_rcb) : null) != null) m_rcb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "switch_block" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new switch_block (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lcb?.Dispose ();
			m_switch_sections_optional?.Dispose ();
			m_rcb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule switch-block

		// Content changing function(s) associated with production(s) of syntax rule switch-block

		//
		// Content changing function associated with following production(s)
		// switch-block -> '{' switch-sections-optional '}'

		//

		public void change(SyntaxTreeToken p_token, switch_sections_optional p_switch_sections_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_block_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lcb = p_token;
			children [1] = m_switch_sections_optional = p_switch_sections_optional;
			children [2] = m_rcb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule switch-block
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lcb != null) && m_lcb.checkInclusion (element) ||
				(m_switch_sections_optional != null) && m_switch_sections_optional.checkInclusion (element) ||
				(m_rcb != null) && m_rcb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule switch-block

		//
		// emit production tree node associated with any production of syntax rule switch-block
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_switch_block_1:
					// emit syntax tree node associated with production
					// switch-block: '{' switch-sections-optional '}'

					s += m_lcb.Emit (depth - 1);
					s += " ";
					s += m_switch_sections_optional.Emit (depth - 1);
					s += " ";
					s += m_rcb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule switch-block
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "switch_block (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_switch_block_1:
					// emit syntax tree node associated with production
					// switch-block: '{' switch-sections-optional '}'

					s += "lcb";
					s += ' ';
					s += m_switch_sections_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rcb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule switch-block

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule switch-block with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			switch_block.production_kind kind = (switch_block.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case switch_block.production_kind.g_switch_block_1:
					// traverse syntax tree node associated with production
					// switch-block: '{' switch-sections-optional '}'

						m_lcb.Visit (visitor, appData);
						m_switch_sections_optional.Visit (visitor, appData);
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
			m_switch_sections_optional?.reparent (this);
			m_rcb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule switch-block
		//

		public void _init ()
		{
			m_lcb = null;
			m_switch_sections_optional = null;
			m_rcb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule switch-block

		// counter of all nodes associated with syntax rule switch-block
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule switch-block
		[DataMember (Name = "m_lcb")] public SyntaxTreeToken m_lcb { get; private set; }
		[DataMember (Name = "m_switch_sections_optional")] public switch_sections_optional m_switch_sections_optional { get; private set; }
		[DataMember (Name = "m_rcb")] public SyntaxTreeToken m_rcb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule switch-block

		// delegate function (callback) prototype associated with syntax rule switch-block
		public delegate bool switch_block_Callback (SyntaxTreeCallbackReason reason, switch_block.production_kind kind, switch_block p_switch_block);

		// event associated with syntax rule switch-block
		public event switch_block_Callback switch_block_Event;

		// event trigger associated with syntax rule switch-block
		public bool Raise_switch_block_Event (SyntaxTreeCallbackReason reason, switch_block.production_kind kind, switch_block p_switch_block)
		{
			bool? status = switch_block_Event?.Invoke (reason, kind, p_switch_block);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule switch-block
		//
		// traverse syntax tree node associated with any production of syntax rule switch-block
		//

		public void Traverse (switch_block p_switch_block)
		{
			if (p_switch_block.isLocked())
				return;
			p_switch_block.dolock();
			switch_block.production_kind kind = (switch_block.production_kind) p_switch_block.kind;
			p_switch_block.turn_reset ();
			if (Raise_switch_block_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_switch_block))
			switch (kind)
			{
				case switch_block.production_kind.g_switch_block_1:
					// traverse syntax tree node associated with production
					// switch-block: '{' switch-sections-optional '}'

					if (Raise_switch_block_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_block))
						Traverse (p_switch_block.m_switch_sections_optional);
					p_switch_block.turn_inc ();
					Raise_switch_block_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_block);
				break;
			}
			Raise_switch_block_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_switch_block);
			p_switch_block.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule switch-block
		//

		public void TraverseCommon (switch_block p_switch_block)
		{
			switch_block.production_kind kind = (switch_block.production_kind) p_switch_block.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_switch_block))
			switch (kind)
			{
				case switch_block.production_kind.g_switch_block_1:
					// traverse syntax tree node associated with production
					// switch-block: '{' switch-sections-optional '}'

						TraverseCommon (p_switch_block.m_lcb);
						TraverseCommon (p_switch_block.m_switch_sections_optional);
						TraverseCommon (p_switch_block.m_rcb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_switch_block);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule switch-block

		//
		// create syntax tree node associated with production
		// switch-block: '{' switch-sections-optional '}'

		//

		public switch_block switch_block_1 (SyntaxTreeToken p_token, switch_sections_optional p_switch_sections_optional, SyntaxTreeToken p_token_1)
		{
			switch_block p_switch_block_ref = new switch_block(p_token, p_switch_sections_optional, p_token_1);
			p_token.parent = p_switch_block_ref;
			p_switch_sections_optional.parent = p_switch_block_ref;
			p_token_1.parent = p_switch_block_ref;
			Raise_switch_block_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_block.production_kind.g_switch_block_1, p_switch_block_ref);
			return p_switch_block_ref;
		}
		#endregion
	};
}
