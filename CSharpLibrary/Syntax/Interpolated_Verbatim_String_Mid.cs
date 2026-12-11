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
	// class associated with syntax rule Interpolated-Verbatim-String-Mid
	//

	[DataContract]
	public class	Interpolated_Verbatim_String_Mid : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Interpolated-Verbatim-String-Mid
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Interpolated-Verbatim-String-Mid
		{
			g_Interpolated_Verbatim_String_Mid_1 = 1,	// interpolated-verbatim-string-elements

		};
		#endregion
		#region production markers associated with the syntax rule Interpolated-Verbatim-String-Mid

		// markers associated with production: Interpolated-Verbatim-String-Mid -> interpolated-verbatim-string-elements

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Interpolated-Verbatim-String-Mid

		// Constructor declaration(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-Mid

		//
		// Constructor associated with the following production(s)
		// Interpolated-Verbatim-String-Mid -> interpolated-verbatim-string-elements

		//

		public Interpolated_Verbatim_String_Mid (SyntaxTreeToken p_token) : base ((uint) ProductionID._Interpolated_Verbatim_String_Mid_ID, (uint) production_kind.g_Interpolated_Verbatim_String_Mid_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interpolated_verbatim_string_elements = p_token;
		}

		public Interpolated_Verbatim_String_Mid () { }

		// Copy constructor

		public Interpolated_Verbatim_String_Mid (Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid) : base (p_Interpolated_Verbatim_String_Mid.id, p_Interpolated_Verbatim_String_Mid.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Interpolated_Verbatim_String_Mid.appInfo;
			switch ((production_kind) p_Interpolated_Verbatim_String_Mid.kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_Mid_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interpolated_verbatim_string_elements = (p_Interpolated_Verbatim_String_Mid.m_interpolated_verbatim_string_elements != null) ? new SyntaxTreeToken (p_Interpolated_Verbatim_String_Mid.m_interpolated_verbatim_string_elements) : null) != null) m_interpolated_verbatim_string_elements.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Interpolated_Verbatim_String_Mid" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Interpolated_Verbatim_String_Mid (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_interpolated_verbatim_string_elements?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Interpolated-Verbatim-String-Mid

		// Content changing function(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-Mid

		//
		// Content changing function associated with following production(s)
		// Interpolated-Verbatim-String-Mid -> interpolated-verbatim-string-elements

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_Interpolated_Verbatim_String_Mid_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interpolated_verbatim_string_elements = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Interpolated-Verbatim-String-Mid
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_interpolated_verbatim_string_elements != null) && m_interpolated_verbatim_string_elements.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Interpolated-Verbatim-String-Mid

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_Mid_1:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid: interpolated-verbatim-string-elements

					s += m_interpolated_verbatim_string_elements.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Interpolated_Verbatim_String_Mid (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Interpolated_Verbatim_String_Mid_1:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid: interpolated-verbatim-string-elements

					s += "interpolated_verbatim_string_elements";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Interpolated-Verbatim-String-Mid

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Interpolated_Verbatim_String_Mid.production_kind kind = (Interpolated_Verbatim_String_Mid.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Mid.production_kind.g_Interpolated_Verbatim_String_Mid_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid: interpolated-verbatim-string-elements

						m_interpolated_verbatim_string_elements.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_interpolated_verbatim_string_elements?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Interpolated-Verbatim-String-Mid
		//

		public void _init ()
		{
			m_interpolated_verbatim_string_elements = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Interpolated-Verbatim-String-Mid

		// counter of all nodes associated with syntax rule Interpolated-Verbatim-String-Mid
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Interpolated-Verbatim-String-Mid
		[DataMember (Name = "m_interpolated_verbatim_string_elements")] public SyntaxTreeToken m_interpolated_verbatim_string_elements { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Interpolated-Verbatim-String-Mid

		// delegate function (callback) prototype associated with syntax rule Interpolated-Verbatim-String-Mid
		public delegate bool Interpolated_Verbatim_String_Mid_Callback (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_Mid.production_kind kind, Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid);

		// event associated with syntax rule Interpolated-Verbatim-String-Mid
		public event Interpolated_Verbatim_String_Mid_Callback Interpolated_Verbatim_String_Mid_Event;

		// event trigger associated with syntax rule Interpolated-Verbatim-String-Mid
		public bool Raise_Interpolated_Verbatim_String_Mid_Event (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_Mid.production_kind kind, Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid)
		{
			bool? status = Interpolated_Verbatim_String_Mid_Event?.Invoke (reason, kind, p_Interpolated_Verbatim_String_Mid);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Interpolated-Verbatim-String-Mid
		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid
		//

		public void Traverse (Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid)
		{
			if (p_Interpolated_Verbatim_String_Mid.isLocked())
				return;
			p_Interpolated_Verbatim_String_Mid.dolock();
			Interpolated_Verbatim_String_Mid.production_kind kind = (Interpolated_Verbatim_String_Mid.production_kind) p_Interpolated_Verbatim_String_Mid.kind;
			p_Interpolated_Verbatim_String_Mid.turn_reset ();
			if (Raise_Interpolated_Verbatim_String_Mid_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Interpolated_Verbatim_String_Mid))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Mid.production_kind.g_Interpolated_Verbatim_String_Mid_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid: interpolated-verbatim-string-elements

				break;
			}
			Raise_Interpolated_Verbatim_String_Mid_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Interpolated_Verbatim_String_Mid);
			p_Interpolated_Verbatim_String_Mid.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid
		//

		public void TraverseCommon (Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid)
		{
			Interpolated_Verbatim_String_Mid.production_kind kind = (Interpolated_Verbatim_String_Mid.production_kind) p_Interpolated_Verbatim_String_Mid.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Interpolated_Verbatim_String_Mid))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Mid.production_kind.g_Interpolated_Verbatim_String_Mid_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid: interpolated-verbatim-string-elements

						TraverseCommon (p_Interpolated_Verbatim_String_Mid.m_interpolated_verbatim_string_elements);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Interpolated_Verbatim_String_Mid);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Interpolated-Verbatim-String-Mid

		//
		// create syntax tree node associated with production
		// Interpolated-Verbatim-String-Mid: interpolated-verbatim-string-elements

		//

		public Interpolated_Verbatim_String_Mid Interpolated_Verbatim_String_Mid_1 (SyntaxTreeToken p_token)
		{
			Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid_ref = new Interpolated_Verbatim_String_Mid(p_token);
			p_token.parent = p_Interpolated_Verbatim_String_Mid_ref;
			Raise_Interpolated_Verbatim_String_Mid_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Interpolated_Verbatim_String_Mid.production_kind.g_Interpolated_Verbatim_String_Mid_1, p_Interpolated_Verbatim_String_Mid_ref);
			return p_Interpolated_Verbatim_String_Mid_ref;
		}
		#endregion
	};
}
