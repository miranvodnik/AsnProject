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
	// class associated with syntax rule tuple-element-ref
	//

	[DataContract]
	public class	tuple_element_ref : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule tuple-element-ref
		public enum production_kind : ushort	// enumerated production(s) of syntax rule tuple-element-ref
		{
			g_tuple_element_ref_1 = 1,	// identifier ':'

		};
		#endregion
		#region production markers associated with the syntax rule tuple-element-ref

		// markers associated with production: tuple-element-ref -> identifier ':'

		public enum production_marker_1 : ushort
		{
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule tuple-element-ref

		// Constructor declaration(s) associated with production(s) of syntax rule tuple-element-ref

		//
		// Constructor associated with the following production(s)
		// tuple-element-ref -> identifier ':'

		//

		public tuple_element_ref (identifier p_identifier, SyntaxTreeToken p_token) : base ((uint) ProductionID._tuple_element_ref_ID, (uint) production_kind.g_tuple_element_ref_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_identifier = p_identifier;
			children[1] = m_colon = p_token;
		}

		public tuple_element_ref () { }

		// Copy constructor

		public tuple_element_ref (tuple_element_ref p_tuple_element_ref) : base (p_tuple_element_ref.id, p_tuple_element_ref.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_tuple_element_ref.appInfo;
			switch ((production_kind) p_tuple_element_ref.kind)
			{
				case production_kind.g_tuple_element_ref_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_identifier = (p_tuple_element_ref.m_identifier != null) ? new identifier (p_tuple_element_ref.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_colon = (p_tuple_element_ref.m_colon != null) ? new SyntaxTreeToken (p_tuple_element_ref.m_colon) : null) != null) m_colon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "tuple_element_ref" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new tuple_element_ref (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_colon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule tuple-element-ref

		// Content changing function(s) associated with production(s) of syntax rule tuple-element-ref

		//
		// Content changing function associated with following production(s)
		// tuple-element-ref -> identifier ':'

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_element_ref_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_identifier = p_identifier;
			children [1] = m_colon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule tuple-element-ref
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule tuple-element-ref

		//
		// emit production tree node associated with any production of syntax rule tuple-element-ref
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_tuple_element_ref_1:
					// emit syntax tree node associated with production
					// tuple-element-ref: identifier ':'

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule tuple-element-ref
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "tuple_element_ref (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_tuple_element_ref_1:
					// emit syntax tree node associated with production
					// tuple-element-ref: identifier ':'

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "colon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule tuple-element-ref

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element-ref with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			tuple_element_ref.production_kind kind = (tuple_element_ref.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case tuple_element_ref.production_kind.g_tuple_element_ref_1:
					// traverse syntax tree node associated with production
					// tuple-element-ref: identifier ':'

						m_identifier.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_colon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule tuple-element-ref
		//

		public void _init ()
		{
			m_identifier = null;
			m_colon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule tuple-element-ref

		// counter of all nodes associated with syntax rule tuple-element-ref
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule tuple-element-ref
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule tuple-element-ref

		// delegate function (callback) prototype associated with syntax rule tuple-element-ref
		public delegate bool tuple_element_ref_Callback (SyntaxTreeCallbackReason reason, tuple_element_ref.production_kind kind, tuple_element_ref p_tuple_element_ref);

		// event associated with syntax rule tuple-element-ref
		public event tuple_element_ref_Callback tuple_element_ref_Event;

		// event trigger associated with syntax rule tuple-element-ref
		public bool Raise_tuple_element_ref_Event (SyntaxTreeCallbackReason reason, tuple_element_ref.production_kind kind, tuple_element_ref p_tuple_element_ref)
		{
			bool? status = tuple_element_ref_Event?.Invoke (reason, kind, p_tuple_element_ref);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule tuple-element-ref
		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element-ref
		//

		public void Traverse (tuple_element_ref p_tuple_element_ref)
		{
			if (p_tuple_element_ref.isLocked())
				return;
			p_tuple_element_ref.dolock();
			tuple_element_ref.production_kind kind = (tuple_element_ref.production_kind) p_tuple_element_ref.kind;
			p_tuple_element_ref.turn_reset ();
			if (Raise_tuple_element_ref_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_tuple_element_ref))
			switch (kind)
			{
				case tuple_element_ref.production_kind.g_tuple_element_ref_1:
					// traverse syntax tree node associated with production
					// tuple-element-ref: identifier ':'

					if (Raise_tuple_element_ref_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_element_ref))
						Traverse (p_tuple_element_ref.m_identifier);
					p_tuple_element_ref.turn_inc ();
					Raise_tuple_element_ref_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_element_ref);
				break;
			}
			Raise_tuple_element_ref_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_tuple_element_ref);
			p_tuple_element_ref.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-element-ref
		//

		public void TraverseCommon (tuple_element_ref p_tuple_element_ref)
		{
			tuple_element_ref.production_kind kind = (tuple_element_ref.production_kind) p_tuple_element_ref.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_tuple_element_ref))
			switch (kind)
			{
				case tuple_element_ref.production_kind.g_tuple_element_ref_1:
					// traverse syntax tree node associated with production
					// tuple-element-ref: identifier ':'

						TraverseCommon (p_tuple_element_ref.m_identifier);
						TraverseCommon (p_tuple_element_ref.m_colon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_tuple_element_ref);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule tuple-element-ref

		//
		// create syntax tree node associated with production
		// tuple-element-ref: identifier ':'

		//

		public tuple_element_ref tuple_element_ref_1 (identifier p_identifier, SyntaxTreeToken p_token)
		{
			tuple_element_ref p_tuple_element_ref_ref = new tuple_element_ref(p_identifier, p_token);
			p_identifier.parent = p_tuple_element_ref_ref;
			p_token.parent = p_tuple_element_ref_ref;
			Raise_tuple_element_ref_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_element_ref.production_kind.g_tuple_element_ref_1, p_tuple_element_ref_ref);
			return p_tuple_element_ref_ref;
		}
		#endregion
	};
}
