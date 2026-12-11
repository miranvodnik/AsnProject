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
	// class associated with syntax rule variance-annotation
	//

	[DataContract]
	public class	variance_annotation : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variance-annotation
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variance-annotation
		{
			g_variance_annotation_1 = 1,	// in

			g_variance_annotation_2 = 2,	// out

		};
		#endregion
		#region production markers associated with the syntax rule variance-annotation

		// markers associated with production: variance-annotation -> in

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: variance-annotation -> out

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variance-annotation

		// Constructor declaration(s) associated with production(s) of syntax rule variance-annotation

		//
		// Constructor associated with the following production(s)
		// variance-annotation -> in

		// variance-annotation -> out

		//

		public variance_annotation (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._variance_annotation_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_variance_annotation_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_in = p_token;
				break;
			case production_kind.g_variance_annotation_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_out = p_token;
				break;
			default:
				{
					string[] args = new string[] { "variance_annotation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public variance_annotation () { }

		// Copy constructor

		public variance_annotation (variance_annotation p_variance_annotation) : base (p_variance_annotation.id, p_variance_annotation.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variance_annotation.appInfo;
			switch ((production_kind) p_variance_annotation.kind)
			{
				case production_kind.g_variance_annotation_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_in = (p_variance_annotation.m_in != null) ? new SyntaxTreeToken (p_variance_annotation.m_in) : null) != null) m_in.parent = this;
					break;
				case production_kind.g_variance_annotation_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_out = (p_variance_annotation.m_out != null) ? new SyntaxTreeToken (p_variance_annotation.m_out) : null) != null) m_out.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variance_annotation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variance_annotation (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_in?.Dispose ();
			m_out?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variance-annotation

		// Content changing function(s) associated with production(s) of syntax rule variance-annotation

		//
		// Content changing function associated with following production(s)
		// variance-annotation -> in

		// variance-annotation -> out

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_variance_annotation_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_in = p_token;
				break;
			case production_kind.g_variance_annotation_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_out = p_token;
				break;
			default:
				{
					string[] args = new string[] { "variance_annotation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variance-annotation
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_in != null) && m_in.checkInclusion (element) ||
				(m_out != null) && m_out.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variance-annotation

		//
		// emit production tree node associated with any production of syntax rule variance-annotation
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variance_annotation_1:
					// emit syntax tree node associated with production
					// variance-annotation: in

					s += m_in.Emit (depth - 1);
				break;
				case production_kind.g_variance_annotation_2:
					// emit syntax tree node associated with production
					// variance-annotation: out

					s += m_out.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variance-annotation
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variance_annotation (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variance_annotation_1:
					// emit syntax tree node associated with production
					// variance-annotation: in

					s += "in";
				break;
				case production_kind.g_variance_annotation_2:
					// emit syntax tree node associated with production
					// variance-annotation: out

					s += "out";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variance-annotation

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variance-annotation with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variance_annotation.production_kind kind = (variance_annotation.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variance_annotation.production_kind.g_variance_annotation_1:
					// traverse syntax tree node associated with production
					// variance-annotation: in

						m_in.Visit (visitor, appData);
				break;
				case variance_annotation.production_kind.g_variance_annotation_2:
					// traverse syntax tree node associated with production
					// variance-annotation: out

						m_out.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_in?.reparent (this);
			m_out?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variance-annotation
		//

		public void _init ()
		{
			m_in = null;
			m_out = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variance-annotation

		// counter of all nodes associated with syntax rule variance-annotation
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variance-annotation
		[DataMember (Name = "m_in")] public SyntaxTreeToken m_in { get; private set; }
		[DataMember (Name = "m_out")] public SyntaxTreeToken m_out { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variance-annotation

		// delegate function (callback) prototype associated with syntax rule variance-annotation
		public delegate bool variance_annotation_Callback (SyntaxTreeCallbackReason reason, variance_annotation.production_kind kind, variance_annotation p_variance_annotation);

		// event associated with syntax rule variance-annotation
		public event variance_annotation_Callback variance_annotation_Event;

		// event trigger associated with syntax rule variance-annotation
		public bool Raise_variance_annotation_Event (SyntaxTreeCallbackReason reason, variance_annotation.production_kind kind, variance_annotation p_variance_annotation)
		{
			bool? status = variance_annotation_Event?.Invoke (reason, kind, p_variance_annotation);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variance-annotation
		//
		// traverse syntax tree node associated with any production of syntax rule variance-annotation
		//

		public void Traverse (variance_annotation p_variance_annotation)
		{
			if (p_variance_annotation.isLocked())
				return;
			p_variance_annotation.dolock();
			variance_annotation.production_kind kind = (variance_annotation.production_kind) p_variance_annotation.kind;
			p_variance_annotation.turn_reset ();
			if (Raise_variance_annotation_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variance_annotation))
			switch (kind)
			{
				case variance_annotation.production_kind.g_variance_annotation_1:
					// traverse syntax tree node associated with production
					// variance-annotation: in

				break;
				case variance_annotation.production_kind.g_variance_annotation_2:
					// traverse syntax tree node associated with production
					// variance-annotation: out

				break;
			}
			Raise_variance_annotation_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variance_annotation);
			p_variance_annotation.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variance-annotation
		//

		public void TraverseCommon (variance_annotation p_variance_annotation)
		{
			variance_annotation.production_kind kind = (variance_annotation.production_kind) p_variance_annotation.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variance_annotation))
			switch (kind)
			{
				case variance_annotation.production_kind.g_variance_annotation_1:
					// traverse syntax tree node associated with production
					// variance-annotation: in

						TraverseCommon (p_variance_annotation.m_in);
				break;
				case variance_annotation.production_kind.g_variance_annotation_2:
					// traverse syntax tree node associated with production
					// variance-annotation: out

						TraverseCommon (p_variance_annotation.m_out);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variance_annotation);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variance-annotation

		//
		// create syntax tree node associated with production
		// variance-annotation: in

		//

		public variance_annotation variance_annotation_1 (SyntaxTreeToken p_token)
		{
			variance_annotation p_variance_annotation_ref = new variance_annotation(p_token, 1);
			p_token.parent = p_variance_annotation_ref;
			Raise_variance_annotation_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variance_annotation.production_kind.g_variance_annotation_1, p_variance_annotation_ref);
			return p_variance_annotation_ref;
		}

		//
		// create syntax tree node associated with production
		// variance-annotation: out

		//

		public variance_annotation variance_annotation_2 (SyntaxTreeToken p_token)
		{
			variance_annotation p_variance_annotation_ref = new variance_annotation(p_token, 2);
			p_token.parent = p_variance_annotation_ref;
			Raise_variance_annotation_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variance_annotation.production_kind.g_variance_annotation_2, p_variance_annotation_ref);
			return p_variance_annotation_ref;
		}
		#endregion
	};
}
